using System;
using System.Collections.Generic;
using UnityEngine;

public class RobotBase : MonoBehaviour
{
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected float health = 10;
    [SerializeField] protected float arrivalDistance = 0.05f;
    [SerializeField] private Color slowTintColor = Color.green;
    [SerializeField] private GameObject selectionIndicator;
    public virtual bool isCatchable => false; // Default implementation, can be overridden by subclasses
    public virtual bool tryCatch() => false; 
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
    private float slowDuration = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    
    protected virtual void Awake()
    {
    // Initialize maxHealth and get the SpriteRenderer component
        maxHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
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
        if (isDead)
            return;

        health -= damage;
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
    }

    // Moves the enemy along the path towards the next waypoint
    private void Move()
    {
        Vector3 targetPosition = path.GetPosition(targetedWaypointIndex);

        // Check if the enemy is currently slowed and adjust speed and color accordingly
        bool isSlowed = Time.time < slowDuration;
        float currentSpeed = isSlowed ? speed * slowMultiplier : speed;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = isSlowed ? slowTintColor : originalColor;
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
    
    // Called when the enemy reaches the end of the path and destroys them (More to come in the future, like dealing damage to the player)
    protected virtual void OnPathCompleted()
    {
        Debug.Log($"{name} reached the end of the path.");
        OnDespawn?.Invoke(this);
        Destroy(gameObject);
    }

    // Handles the death of the enemy, invokes death events, and destroys the game object
    protected virtual void Die()
    {
        isDead = true;
        OnDeath?.Invoke(this);
        OnDespawn?.Invoke(this);
        Destroy(gameObject);
    }

    // Applies a slow effect to the enemy, modifying its speed for a specified duration (Bloog only rn)
    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = multiplier;
        slowDuration = Time.time + duration;
    }
}
