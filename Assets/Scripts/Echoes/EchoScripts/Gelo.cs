using UnityEngine;

public class Gelo : EchoBase
{
    protected override string attackDesc => "Shoots a projectile that damages and applies a freeze stack on the enemy. After 3 stacks, the enemy is frozen in place for a few seconds.";
    public override string echoName => "Gelo"; // Name of the Gelo echo
    protected override int echoId => 7; // Unique echo ID for Gelo
    private RobotBase lockedTarget;

    //Makes it so Gelo locks onto a single target unlike other echoes so that it has a better chance of applying the freeze effect
    protected override bool TryAttack()
    {
        if (lockedTarget == null || !lockedTarget.isAlive || !InRange(lockedTarget))
        {
            lockedTarget = FindTarget();
        }

        if (lockedTarget == null) return false;

        FireAt(lockedTarget);
        return true;
    }

    private bool InRange(RobotBase target)
    {
        return (target.transform.position - transform.position).sqrMagnitude <= range * range;
    }
    protected override void OnAttack(RobotBase target)
    {
        target.ApplyFreezeStack();
    }
}
