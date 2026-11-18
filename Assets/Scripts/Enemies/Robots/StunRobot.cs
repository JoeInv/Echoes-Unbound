using UnityEngine;

public class StunRobot : RobotBase
{
    [SerializeField] private float stunDuration = 2f; // Duration of the stun effect in seconds
    [SerializeField] private float stunRange = 3f; // Range within which the stun effect is applied
    [SerializeField] private float stunCooldown = 5f; // Cooldown time before the stun can be applied again

    private float cooldownTimer = 0f;


    protected override void Awake()
    {
        base.Awake();
        cooldownTimer = Random.Range(-1f, stunCooldown); // Randomize the initial stun timer to stagger activation among multiple StunRobots
    }
    
    protected override void Update()
    {
        base.Update();
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            ApplyStun();
            cooldownTimer = stunCooldown; // Reset the cooldown timer
        }
    }

    //Stuns every echo within the stun range for 2 seconds
    private void ApplyStun()
    {
        foreach (EchoBase echo in EchoBase.ActiveEchoes)
        {
            if (echo == null) continue; // Skip if the echo is null (might have been destroyed)
            
            float distance = (echo.transform.position - transform.position).sqrMagnitude;
            if (distance <= stunRange * stunRange)
            {
                echo.ApplyStun(stunDuration);
            }
        }   
    }
}
