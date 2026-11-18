using System.Collections;
using UnityEngine;

public class Fungoid : EchoBase
{
    protected override string attackDesc => "Slams into an enemy, dealing damage and stunning them for a few seconds then coolsdown";
    public override string echoName => "Fungoid"; // Name of the Fungoid echo
    protected override int echoId => 6; // Unique echo ID for Fungoid
    [SerializeField] private float stunDuration = 1.5f;
    protected override void FireAt(RobotBase target)
    {
        PlayAttackAnimation(target);
        StartCoroutine(HandleImpactAfterDelay(target));
    }

    private IEnumerator HandleImpactAfterDelay(RobotBase target)
    {
        yield return new WaitForSeconds(0.5f);
        HandleImpact(target);
    }
    
    protected override void OnAttack(RobotBase target)
    {
        target.ApplySlow(0f, stunDuration); 
    }

    protected override void PlayAttackAnimation(RobotBase target)
    {
        if (animator == null) return;
        Vector3 offset = target.transform.position - transform.position;
        string trigger = offset.x >= 0 ? "AttackE" : "AttackW";
        animator.SetTrigger(trigger); 
    }

    protected override void OnCooldownChanged(bool isOnCooldown)
    {
        if (animator != null)
        {
            animator.SetBool("OnCooldown", isOnCooldown);
        }
    }

}
