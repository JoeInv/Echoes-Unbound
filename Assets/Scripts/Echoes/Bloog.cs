using UnityEngine;

public class Bloog : EchoBase
{
   [SerializeField] private float slowMultiplier = 0.5f;
   [SerializeField] private float slowDuration = 2f;
    protected override void OnAttack(RobotBase target)
    {
        target.ApplySlow(slowMultiplier, slowDuration);
    }
}
