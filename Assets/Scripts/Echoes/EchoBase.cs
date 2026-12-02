using UnityEngine;
using System.Collections.Generic;


//This script is used as the base class for all echoes. It handles the attacking, upgrades, range indicator, buffing, etc.
public class EchoBase : MonoBehaviour, IsSelectable
{
    public enum UpgradeType
    {
        Damage,
        Range,
        AttackSpeed
    }
    [HideInInspector] public PlacementSpot occupiedSpot;
    [SerializeField] protected float range = 3f;
    [SerializeField] protected float damage = 1f;
    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected Projectile projectilePrefab;
    protected Animator animator;
    private int fusionLvl = 1;
    private const float StatBonus = 1.1f; //Used for fusion lvl 2
    private const float UpgradeDiscount = 0.8f; //Used for fusion lvl 3
    protected virtual string attackDesc => "";
    public string AttackDesc => attackDesc;
    public Upgrade[] GetUpgrades(UpgradeType type) => GetTiers(type);
    public virtual string echoName => "Unknown Echo";
    protected virtual int echoId => 0; // Default echo ID, should be overridden in derived classes
    public int EchoId => echoId; // Public getter for echoId
    private float cooldownTimer = 0f;
    public static readonly List<EchoBase> ActiveEchoes = new List<EchoBase>();
    [SerializeField] private GameObject selectionIndicator;
    [SerializeField] private Upgrade[] damageUpgrades;
    [SerializeField] private Upgrade[] rangeUpgrades;
    [SerializeField] private Upgrade[] attackSpeedUpgrades;
    private LineRenderer rangeIndicator;
    private const int rangeCircleSegments = 48;
    private static Material rangeIndicatorMaterial;
    private Color rangeIndicatorColor = Color.white;

    private int damageTier = 0;
    private int rangeTier = 0;
    private int attackSpeedTier = 0;
    private float stunTimer = 0f;
    private bool stunned = false;
    private Color originalColor;

    //Applys a stun to the echo for x seconds
    public void ApplyStun(float duration)
    {
        stunTimer = Mathf.Max(stunTimer, duration);
    }

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        originalColor = GetComponent<SpriteRenderer>().color;
        CreateRangeIndicator();
    }

    public void SetFusionLevel(int lvl)
    {
        fusionLvl = lvl;
        if (fusionLvl >= 2)
        {
            damage *= StatBonus;
            range *= StatBonus;
            UpdateRangeIndicator();
        }
    }

    //Creates a range circle ingame so players can see how far the echoes can reach
    private void CreateRangeIndicator()
    {
        if (rangeIndicatorMaterial == null)
        {
            rangeIndicatorMaterial = new Material(Shader.Find("Sprites/Default"));
        }

        GameObject indicator = new GameObject("RangeIndicator");
        indicator.transform.SetParent(transform, false);

        rangeIndicator = indicator.AddComponent<LineRenderer>();
        rangeIndicator.useWorldSpace = false;
        rangeIndicator.loop = true;
        rangeIndicator.positionCount = rangeCircleSegments;
        rangeIndicator.startWidth = 0.05f;
        rangeIndicator.endWidth = 0.05f;
        rangeIndicator.material = rangeIndicatorMaterial;
        rangeIndicator.startColor = rangeIndicatorColor;
        rangeIndicator.endColor = rangeIndicatorColor;
        rangeIndicator.sortingOrder = 6;

        UpdateRangeIndicator();
        indicator.SetActive(false); // Initially hide the range indicator
    }

    //Updates the range indicator based on the echoes range
    //Also needed for when an echoes range is upgraded
    private void UpdateRangeIndicator()
    {
        if (echoId == 3) return; //3 = Nomed, who is able to hit enemies anywhere on the map
        if (rangeIndicator == null) return;

        float scaleX = transform.localScale.x != 0f ? transform.localScale.x : 1f;
        float scaleY = transform.localScale.y != 0f ? transform.localScale.y : 1f;

        for (int i = 0; i < rangeCircleSegments; i++)
        {
            float angle = (float)i / rangeCircleSegments *  Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * range / scaleX;
            float y = Mathf.Sin(angle) * range / scaleY;
            Vector3 position = new Vector3(x, y, 0);
            rangeIndicator.SetPosition(i, position);
        }
    }

    //Plays the attack animation based on the position of the enemy to the echo
    protected virtual void PlayAttackAnimation(RobotBase target)
    {
        if (animator == null) return;

        Vector3 offset = target.transform.position - transform.position;
        string trigger;

        if (Mathf.Abs(offset.x) > Mathf.Abs(offset.y))
        {
            trigger = offset.x > 0 ? "AttackE" : "AttackW";
        }
        else
        {
            trigger = offset.y > 0 ? "AttackN" : "AttackS";
        }

        animator.SetTrigger(trigger);
    }
    protected virtual void OnEnable()
    {
        // Add this echo to the list of active echoes when it is enabled
        ActiveEchoes.Add(this);
    }

    protected virtual void OnDisable()
    {
        // Remove this echo from the list of active echoes when it is disabled
        ActiveEchoes.Remove(this);
    }

    //When an echo is selected it shows they are selected and shows the range indicator
    public void SetSelectionIndicator(bool isSelected)
    {
        if (selectionIndicator != null)
        {
            selectionIndicator.SetActive(isSelected);
        }
        if (rangeIndicator != null)
        {
            rangeIndicator.gameObject.SetActive(isSelected);
        }
    }

    protected virtual void Update()
    {
        if (stunTimer > 0f)
        {
            GetComponent<SpriteRenderer>().color = Color.yellow;  
            stunTimer -= Time.deltaTime;
            stunned = true;
            return; // Skip attack logic if stunned
        }
        //Added this because initially GetComponent<SpriteRenderer>().color = originalColor would run every frame and adding this bool fixes that issue
        if (stunned)
        {
            GetComponent<SpriteRenderer>().color = originalColor;
            stunned = false;
        }
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer > 0f) return;
        OnCooldownChanged(false);

        if (TryAttack())
        {
            cooldownTimer = attackCooldown;
            OnCooldownChanged(true);
        }
    }

    //Used only for Fungoid at the moment since he has a cooldown animation I wanted to include
    protected virtual void OnCooldownChanged(bool isOnCooldown) {}

    protected virtual bool TryAttack()
    {
        RobotBase target = FindTarget();
        if (target == null) return false;

        FireAt(target);
        return true;
    }

    protected virtual void FireAt(RobotBase target)
    {
        PlayAttackAnimation(target);
        Projectile projectile = projectilePrefab != null ?
        Instantiate(projectilePrefab) : new GameObject($"{name} Projectile").AddComponent<Projectile>();
        projectile.Launch(transform.position, target, HandleImpact);
    }

    //Deals damage to the target and invokes OnAttack for any additional behavior
    protected virtual void HandleImpact(RobotBase target)
    {
        if (target == null) return;
        
        target.TakeDamage(damage * GetBuffMultiplier());
        OnAttack(target);
    }

    //Checks to see what IBuffSource is in range (Only Sprig for now) and applies the buff
    protected float GetBuffMultiplier()
    {
        float multiplier = 1f;
        foreach (EchoBase echo in ActiveEchoes)
        {
            if (echo == this || echo == null) continue;
            if (echo is not IBuffSource buffSource) continue;

            float distance = (echo.transform.position - transform.position).sqrMagnitude;
            if (distance <= buffSource.BuffRadius * buffSource.BuffRadius) //BuffRadius = Sprig's range
            {
                multiplier = Mathf.Max(multiplier, buffSource.BuffMultiplier);
            }
        }
        return multiplier;
    }

    protected virtual void OnAttack(RobotBase target)
    {
        // This method can be overridden in derived classes to implement custom behavior when an attack occurs.
    }

    // Finds the closest enemy within range
    protected RobotBase FindTarget()
    {
        RobotBase closestEnemy = null;
        float closestDistance = range * range;

        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            if (enemy == null || !enemy.isAlive)
                continue;
            
            float distance = (enemy.transform.position - transform.position).sqrMagnitude;

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }
        return closestEnemy;
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize the attack range in the editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private Upgrade[] GetTiers(UpgradeType type)
    {
       switch (type)
        {
            case UpgradeType.Damage:
                return damageUpgrades;
            case UpgradeType.Range:
                return rangeUpgrades;
            case UpgradeType.AttackSpeed:
                return attackSpeedUpgrades;
            default:
                return null;
        }
    }

    public string GetUpgradeTypeName(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Damage:
                return "Damage";
            case UpgradeType.Range:
                return "Range";
            case UpgradeType.AttackSpeed:
                return "Cooldown";
            default:
                return "Unknown";
        }
    }

    public int GetCurrentTier(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Damage:
                return damageTier;
            case UpgradeType.Range:
                return rangeTier;
            case UpgradeType.AttackSpeed:
                return attackSpeedTier;
            default:
                return 0;
        }
    }

    public float GetCurrentValue(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Damage:
                return damage;
            case UpgradeType.Range:
                return range;
            case UpgradeType.AttackSpeed:
                return attackCooldown;
            default:
                return 0f;
        }
    }

    public float GetBonusValue(UpgradeType type)
    {
        if (IsMaxedOut(type)) return GetCurrentValue(type); // No bonus if maxed out
        float bonus = GetTiers(type)[GetCurrentTier(type)].bonus;
        float currentValue = GetCurrentValue(type);

        if (type == UpgradeType.AttackSpeed)
        {
            return Mathf.Max(0.1f, currentValue - bonus); // Ensure attack speed doesn't go below 0.1
        }
        else
        {
            return currentValue + bonus;
        }

    }

    public int GetMaxTier(UpgradeType type)
    {
        Upgrade[] tiers = GetTiers(type);
        return tiers != null ? tiers.Length : 0;
    }

    public bool IsMaxedOut(UpgradeType type) => GetCurrentTier(type) >= GetMaxTier(type);

    private float UpgradeCostDiscount => fusionLvl >= 3 ? UpgradeDiscount : 1f;
    public int GetNextUpgradeCost(UpgradeType type)
    {
        if (IsMaxedOut(type)) return -1; // No more upgrades available
        int baseCost = GetTiers(type)[GetCurrentTier(type)].cost;
        return Mathf.RoundToInt(baseCost * UpgradeCostDiscount);
    }

    public bool TryUpgrade(UpgradeType type)
    {
        if (IsMaxedOut(type)) return false;

        Upgrade tiers = GetTiers(type)[GetCurrentTier(type)];

        if (!Currency.Instance.SpendCurrency(GetNextUpgradeCost(type)))
        {
            Debug.Log($"Not enough currency to upgrade {type}. Required: {tiers.cost}, Available: {Currency.Instance.CurrentCurrency}");
            return false; // Not enough currency
        }

        // Apply the upgrade effect based on the type
        switch (type)
        {
            case UpgradeType.Damage:
                damage += tiers.bonus;
                damageTier++;
                break;
            case UpgradeType.Range:
                range += tiers.bonus;
                rangeTier++;
                UpdateRangeIndicator(); // Update the range indicator to reflect the new range
                break;
            case UpgradeType.AttackSpeed:
                attackCooldown = Mathf.Max(0.1f, attackCooldown - tiers.bonus);// Assuming bonus is a reduction in cooldown
                attackSpeedTier++;
                break;
        }

        return true; // Upgrade successful
    }
}
