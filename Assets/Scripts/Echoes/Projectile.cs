using System;
using UnityEngine;

//This script is used for the basic projectile that some of the echoes fire
public class Projectile : MonoBehaviour
{
   [SerializeField] private float speed = 5f;
   [SerializeField] private float lifetime = 1f;
   private RobotBase target;
   private Action<RobotBase> onImpact;
   private float expireTime;

// Initializes the projectile and sets it to be destroyed after a certain lifetime
   public void Launch(Vector3 startPosition, RobotBase target, Action<RobotBase> onImpact)
   {
       transform.position = startPosition;
       this.target = target;
       this.onImpact = onImpact;
       expireTime = Time.time + lifetime;
   }
   private void Update()
   {
    // If the target is null or not alive, destroy the projectile
       if (target == null || !target.isAlive)
       {
           Destroy(gameObject);
           return;
       }

    // If the projectile has exceeded its lifetime, destroy it
       if (Time.time >= expireTime)
       {
           Destroy(gameObject);
           return;
       }

    // Move the projectile towards the target's position
       transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);

       if (Vector3.Distance(transform.position, target.transform.position) < 0.1f)
       {
           onImpact?.Invoke(target);
           Destroy(gameObject);
       }
   }
}
