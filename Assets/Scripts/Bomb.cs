using UnityEngine;

//This script is used for the bomb prefab that is used when using the Bomb Ability
public class Bomb : MonoBehaviour
{
    // Time before the bomb detonates.
    [SerializeField] private float fuseTime = 1.5f;

    // Radius in which enemies take damage.
    [SerializeField] private float radius = 1.5f;

    // Amount of damage dealt to enemies in range.
    [SerializeField] private float damage = 50f;
    [SerializeField] private AudioClip explosionClip;

    private void Start()
    {
        // Trigger the explosion after the fuse timer expires.
        Invoke(nameof(Explode), fuseTime);
    }

    private void Explode()
    {
        AudioManager.Instance.PlaySFX(explosionClip);
        // Check every active enemy to see if they're close enough to be damaged.
        foreach (RobotBase enemy in RobotBase.ActiveEnemies.ToArray())
        {
            if (enemy == null || !enemy.isAlive) continue;

            // Compare squared distance to avoid taking a square root.
            float sqrDist = (enemy.transform.position - transform.position).sqrMagnitude;
            if (sqrDist <= radius * radius)
            {
                enemy.TakeDamage(damage);
            }
        }

        // Remove the bomb a moment later to allow any visual effects to play.
        Destroy(gameObject, 0.3f);
    }
}
