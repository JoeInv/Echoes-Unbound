using System.Collections;
using UnityEngine;

public class Spike : EchoBase
{
    protected override string attackDesc => "Damages all nearby enemies in range";
    public override string echoName => "Spike"; // Name of the Spike echo
    protected override int echoId => 8; // Unique echo ID for Spike

    [SerializeField] private float impactDelay = 0.3f;

    //Hits all enemies in range once
    protected override bool TryAttack()
    {
        bool hitAny = false;
        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            if (enemy == null || !enemy.isAlive) continue;

            float distance = (enemy.transform.position - transform.position).sqrMagnitude;
            if (distance <= range * range)
            {
                StartCoroutine(ApplyImpactAfterDelay(enemy));
                hitAny = true;
            }
        }
        if (hitAny)
        {
            PlayAttackAnimation(null);
        }
        return hitAny;
    }

    private IEnumerator ApplyImpactAfterDelay(RobotBase enemy)
    {
        yield return new WaitForSeconds(impactDelay);

        if (enemy != null && enemy.isAlive)
        {
            HandleImpact(enemy);
        }
    }

    protected override void PlayAttackAnimation(RobotBase target)
    {
        if (animator == null) return; 
        animator.SetTrigger("Attack");
    }
}
