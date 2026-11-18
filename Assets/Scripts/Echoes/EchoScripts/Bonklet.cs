using System.Collections.Generic;
using UnityEngine;

public class Bonklet : EchoBase
{
    protected override string attackDesc => "Throws a bone at its enemies that bounce off it and hits up to 3 nearby enemies";
    public override string echoName => "Bonklet"; // Name of the Bonklet echo
    protected override int echoId => 12; // Unique echo ID for Bonklet
    [SerializeField] private float bounceRange = 2f;
    [SerializeField] private int maxBounces = 3;

    protected override void OnAttack(RobotBase target)
    {
       var alreadyHit = new HashSet<RobotBase> {target};
       ContinueBounce(target, alreadyHit, maxBounces);
    }

    //Launches a bone projectile that bounces between enemies and hits the next closest target that hasn't been hit yet up to the max bounces
    private void ContinueBounce(RobotBase currentTarget, HashSet<RobotBase> alreadyHitTargets, int remainingBounces)
    {
        if (remainingBounces <= 0) return;

        RobotBase nextTarget = FindBounceTarget(currentTarget, alreadyHitTargets);
        if (nextTarget == null) return;

        alreadyHitTargets.Add(nextTarget);

        //Gives the effect that the bone is bouncing from one enemy to the next
        Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity).GetComponent<Projectile>();
        projectile.Launch(currentTarget.transform.position, nextTarget, (hitTarget) =>
        {
            hitTarget.TakeDamage(damage * GetBuffMultiplier());
            ContinueBounce(hitTarget, alreadyHitTargets, remainingBounces - 1);
        });
    }

    private RobotBase FindBounceTarget(RobotBase initialTarget, HashSet<RobotBase> alreadyHitTargets)
    {
        RobotBase closest = null;
        float closestDist = bounceRange * bounceRange;

        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            //If the enemy has already been hit or doesn't exist it skips this
            if (enemy == null || !enemy.isAlive || alreadyHitTargets.Contains(enemy)) continue;

            //If the enemy is in range then hit it
            float dist = (enemy.transform.position - initialTarget.transform.position).sqrMagnitude;
            if (dist <= closestDist)
            {
                closestDist = dist;
                closest = enemy;
            }
        }
        return closest;
    }
}
