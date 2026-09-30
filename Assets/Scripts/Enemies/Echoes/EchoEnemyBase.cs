using UnityEngine;

public class EchoEnemyBase : RobotBase
{
    public override bool isCatchable => true;
    public float CatchChance => (3 * maxHealth - 2 * health) / (3 * maxHealth); // Catch chance increases as health decreases

    public override bool tryCatch()
    {
        bool success = Random.value < CatchChance;
        Debug.Log(success ? "Catch successful!" : "Catch failed!");
        if (success)
        {
            // Handle successful catch logic here (e.g., remove from game, add to player's collection, etc.)
            Destroy(gameObject); // For now just destroys the game object, but will be replaced
        }
        return success;
    }
}
