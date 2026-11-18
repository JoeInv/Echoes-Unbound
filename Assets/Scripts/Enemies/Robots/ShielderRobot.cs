using UnityEngine;

public class ShielderRobot : RobotBase, IShieldSource
{

    [SerializeField] private float shieldRadius = 2f; // The radius of the shield effect
    [SerializeField] private float shieldCooldown = 5f; // Time in seconds before the shield can be activated again
    [SerializeField] private float shieldDuration = 3f; // Duration in seconds for which the shield remains active
    [SerializeField] private GameObject shieldVisual;
    private bool shieldActive = false; // Indicates whether the shield is currently active
    private float shieldTimer = 0f; // Timer to track the duration of the shield effect
    private float cooldownTimer = 0f;

    public float ShieldRadius => shieldRadius; // Property to get the shield radius
    public bool IsShieldActive => shieldActive; // Property to check if the shield is active
    
    protected override void Awake()
    {
        base.Awake();
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false); // Ensure the shield visual is initially inactive
        }

        cooldownTimer = Random.Range(-1f, shieldCooldown); // Randomize the initial shield timer to stagger activation among multiple ShielderRobots
    }


    protected override void Update()
    {
        base.Update();

        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f)
            {
                shieldActive = false;
                shieldVisual.SetActive(false); // Hide the shield visual
                cooldownTimer = shieldCooldown; // Start cooldown after shield deactivates
            }
        }
        else
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                shieldActive = true;
                shieldVisual.transform.localScale = new Vector3(shieldRadius * 2, shieldRadius * 2, 1); // Adjust the visual scale based on the shield radius
                shieldVisual.SetActive(true); // Show the shield visual
                shieldTimer = shieldDuration; // Activate shield for the specified duration
            }
        }
    }
}
