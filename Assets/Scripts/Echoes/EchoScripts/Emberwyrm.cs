using UnityEngine;

public class Emberwyrm : EchoBase
{
    protected override string attackDesc => "Fires a stream of flames that damages enemies and then coolsdown for a short time";
    public override string echoName => "Emberwyrm"; // Name of the Emberwyrm echo
    protected override int echoId => 10; // Unique echo ID for Emberwyrm

    [SerializeField] private float flameDuration = 2f; // Duration of the flame attack
    [SerializeField] private ParticleSystem flameEffect; // Particle system for the flame effect
    private float tickInterval = 0.2f;
    private bool isActive = false;
    private float activeTimer = 0f;
    private float tickTimer = 0f;
    private float flameCooldownTimer = 0f;

    protected override void Update()
    {
        if (isActive)
        {
            activeTimer -= Time.deltaTime;
            tickTimer -= Time.deltaTime;
            RobotBase target = FindTarget();
            //Starts to fire the flame if an enemy is within range
            if (target != null)
            {
                ShootFlame(target);
                if (tickTimer <= 0f)
                {
                    HandleImpact(target);
                    tickTimer = tickInterval;
                }
            }

            //Stops the flame and starts the cooldown
            if (activeTimer <= 0f)
            {
                isActive = false;
                flameCooldownTimer = attackCooldown;
                if (flameEffect != null)
                {
                    flameEffect.Stop();
                }
            }
        }
        else
        {
            flameCooldownTimer -= Time.deltaTime;
            if (flameCooldownTimer <= 0f && FindTarget() != null)
            {
                isActive = true;
                activeTimer = flameDuration;
                tickTimer = 0f; 
                if (flameEffect != null)
                {
                    flameEffect.Play();
                }
            }
        }
    }

    //Controls where the flame particles shoot so it looks like the enemies are being hit
    private void ShootFlame(RobotBase target)
    {
        if (flameEffect == null) return;

        Vector3 direction = (target.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        flameEffect.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    
}
