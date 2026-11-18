using System;
using System.Collections.Generic;
using UnityEngine;

//This is the base class for all enemy robots. It handles their movement, health, status effects, etc.
public class RobotBase : MonoBehaviour, IsSelectable
{
    [SerializeField] protected int currencyReward = 5;
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected float health = 10;
    [SerializeField] protected float arrivalDistance = 0.05f;
    [SerializeField] private Color slowTintColor = Color.green;
    [SerializeField] private GameObject selectionIndicator;
    public virtual bool isCatchable => false; // Default implementation, can be overridden by subclasses
    public virtual bool tryCatch() => false; 
    [SerializeField] public string enemyName; // Default enemy name, can be overridden by subclasses
    protected float maxHealth;
    protected Path path;
    protected int targetedWaypointIndex;
    private bool isDead;
    public float CurrentHealth => health;
    public float MaxHealth => maxHealth;

    // Static list to keep track of all active enemies in the scene
    public static readonly List<RobotBase> ActiveEnemies = new List<RobotBase>();
    public event Action<RobotBase> OnDeath;
    public event Action<RobotBase> OnDespawn;
    public bool isAlive => !isDead;
    private float slowMultiplier = 1f;
    private float timer = 0f;
    private float slowDuration = 0f;
    private float freezeStack = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Color flashColor = Color.red;
    private float flashDuration = 0.1f;
    private float flashEndTime;
    private bool isFlashing => Time.time < flashEndTime;
    protected Animator animator;
    [SerializeField] private bool useAnimations = false;
    private string currentAnimationState = "";

    protected virtual void Awake()
    {
    // Initialize maxHealth and get the SpriteRenderer component
        maxHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    //Checks if it is within range of another enemy with IShieldSource (Shielder Robot) and if the shield is active
    protected bool IsShielded()
    {
        foreach (RobotBase enemy in ActiveEnemies)
        {
            if (enemy == null) continue;
            if (enemy is not IShieldSource shieldSource) continue;
            if (!shieldSource.IsShieldActive) continue;

            float distance = (enemy.transform.position - transform.position).sqrMagnitude;
            if (distance <= shieldSource.ShieldRadius * shieldSource.ShieldRadius)
            {
                return true;
            }
        }
        return false;
    }

    public void SetSelectionIndicator(bool isSelected)
    {
        if (selectionIndicator != null)
        {
            selectionIndicator.SetActive(isSelected);
        }
    }

    protected virtual void OnEnable()
    {
        // Add this enemy to the list of active enemies when it is enabled
        ActiveEnemies.Add(this);
    }

    protected virtual void OnDisable()
    {
        // Remove this enemy from the list of active enemies when it is disabled
        ActiveEnemies.Remove(this);
    }

    // Initializes the enemy with a given path and sets its starting position
    public void Initialize(Path path)
    {
        this.path = path;
        targetedWaypointIndex = 0;
        transform.position = path.GetPosition(0);
    }

    // Applies damage to the enemy and checks for death
    public void TakeDamage(float damage)
    {
        if (IsShielded()) return;
        if (isDead)
            return;

        health -= damage;
        flashEndTime = Time.time + flashDuration; // Start the flash effect
        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Update()
    {
        if (path == null)
            return;
        
        Move();

        //If 5 seconds have gone by since a freeze stack has been applied then reset it
        if (timer > 5f && freezeStack > 0f)
        {
            freezeStack = 0f;
            timer = 0f;
        }
        else if (freezeStack > 0f)
        {
            timer += Time.deltaTime;
        }
    }

    // Moves the enemy along the path towards the next waypoint
    private void Move()
    {
        Vector3 targetPosition = path.GetPosition(targetedWaypointIndex);
        Vector3 direction = (targetPosition - transform.position).normalized;

        if (direction.sqrMagnitude > 0.0001f)
        {
            UpdateAnimation(direction);
        }

        // Check if the enemy is currently slowed and adjust speed and color accordingly
        bool isSlowed = Time.time < slowDuration;
        float currentSpeed = isSlowed ? speed * slowMultiplier : speed;
        if (spriteRenderer != null)
        {
            UpdateColor(isSlowed);
        }
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= arrivalDistance)
        {
            targetedWaypointIndex++;
            if (targetedWaypointIndex >= path.count)
            {
                OnPathCompleted();
            }
        }
    }

    protected virtual void UpdateAnimation(Vector3 direction)
    {
        if (useAnimations)
        {
            string newAnimationState;
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                newAnimationState = direction.x > 0 ? "WalkE" : "WalkW";
            }
            else
            {
                newAnimationState = direction.y > 0 ? "WalkN" : "WalkS";
            }
            if (currentAnimationState != newAnimationState)
            {
                animator.SetTrigger(newAnimationState);
                currentAnimationState = newAnimationState;
            }
        }
        else 
        {
            if (spriteRenderer == null)
                return;
            if (Mathf.Abs(direction.x) > 0.01f)
            {
                spriteRenderer.flipX = direction.x < 0; // Flip sprite based on horizontal direction
            }
        }
    }

    protected void NotifyDespawn()
    {
        OnDespawn?.Invoke(this);
    }

    //Changes the enemies color based on what's happening to it
    //Flash for dmg and slow for slow/stun effects
    private void UpdateColor(bool isSlowed)
    {
        if (isFlashing)
        {
            spriteRenderer.color = flashColor;
        }
        else if (isSlowed)
        {
            spriteRenderer.color = slowTintColor;
        }
        else
        {
            spriteRenderer.color = originalColor;
        }
    }
    
    // Called when the enemy reaches the end of the path, destroys them, and removes a live from the player
    protected virtual void OnPathCompleted()
    {
        Debug.Log($"{name} reached the end of the path.");
        Lives.Instance?.LoseLife();
        OnDespawn?.Invoke(this);
        Destroy(gameObject);
    }

    // Handles the death of the enemy, invokes death events, and destroys the game object
    protected virtual void Die()
    {
        isDead = true;
        OnDeath?.Invoke(this);
        OnDespawn?.Invoke(this);
        Currency.Instance.AddCurrency(currencyReward); // Reward the player with currency upon enemy death
        Destroy(gameObject);
    }

    // Applies a slow effect to the enemy, modifying its speed for a specified duration (Bloog only rn)
    public void ApplySlow(float multiplier, float duration)
    {
        if (IsShielded()) return; // If the enemy is shielded, do not apply the slow effect
        slowMultiplier = multiplier;
        slowDuration = Time.time + duration;
    }

    public void ApplyFreezeStack()
    {
        if (IsShielded()) return; // If the enemy is shielded, do not apply the freeze stack
        freezeStack++;
        timer = 0f; // Reset the timer whenever a new freeze stack is applied

        if (freezeStack >= 3)
        {
            freezeStack = 0; // Reset the freeze stack
            ApplySlow(0f, 2f); // Freeze the enemy for 2 seconds
        }
    }
}
