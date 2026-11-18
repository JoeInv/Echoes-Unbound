using UnityEngine;

public class Bloog : EchoBase
{
    protected override string attackDesc => "Shoots a slimeball that damages and slows the hit enemy";
    public override string echoName => "Bloog"; // Name of the Bloog echo
    protected override int echoId => 1; // Unique echo ID for Bloog
   [SerializeField] private float slowMultiplier = 0.5f;
   [SerializeField] private float slowDuration = 2f;
    protected override void OnAttack(RobotBase target)
    {
        target.ApplySlow(slowMultiplier, slowDuration);
    }
}
