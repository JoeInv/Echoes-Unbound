using System.Collections;
using UnityEngine;

public class Chomp : EchoBase
{
    protected override string attackDesc => "Chomps down on an enemy dealing a huge amount of damage";
    public override string echoName => "Chomp"; // Name of the Chomp echo
    protected override int echoId => 2; // Unique echo ID for Chomp

    //Bypasses the normal attack since Chomp is a melee echo who doesn't spawn in a projectile
    protected override void FireAt(RobotBase target)
    {
        PlayAttackAnimation(target);
        StartCoroutine(HandleImpactAfterDelay(target));
    }

    private IEnumerator HandleImpactAfterDelay(RobotBase target)
    {
        yield return new WaitForSeconds(0.4f);
        HandleImpact(target);
    }
}
