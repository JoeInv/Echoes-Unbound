using UnityEngine;

public class EchoBase : MonoBehaviour
{
    [SerializeField] private float range = 3f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private Projectile projectilePrefab;
    private float cooldownTimer = 2f;

    void Update()
    {
      cooldownTimer -= Time.deltaTime;
      if (cooldownTimer > 0f) return;

      RobotBase target = FindTarget();
      if (target == null) return;

      FireAt(target);
      cooldownTimer = attackCooldown;
    }

    private void FireAt(RobotBase target)
    {
        Projectile projectile = projectilePrefab != null ?
        Instantiate(projectilePrefab) : new GameObject($"{name} Projectile").AddComponent<Projectile>();
        projectile.Launch(transform.position, target, HandleImpact);
    }

    //Deals damage to the target and invokes OnAttack for any additional behavior
    private void HandleImpact(RobotBase target)
    {
        if (target == null) return;
        
        target.TakeDamage(damage);
        OnAttack(target);
    }

    protected virtual void OnAttack(RobotBase target)
    {
        // This method can be overridden in derived classes to implement custom behavior when an attack occurs.
    }

    // Finds the closest enemy within range
    private RobotBase FindTarget()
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
}
