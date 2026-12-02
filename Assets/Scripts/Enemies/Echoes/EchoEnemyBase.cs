using UnityEngine;


//This script is the base that all enemy echoes use with the only thing that needs to be changed being the id so it knows which echo is caught
public class EchoEnemyBase : RobotBase
{
    public override bool isCatchable => true;
    private float minCatchChance = 0.15f;
    private float maxCatchChance = 1f;
    [SerializeField] private int echoID; // Unique echo ID for this enemy
    public int EchoId => echoID; 
    public float CatchChance => Mathf.Lerp(maxCatchChance, minCatchChance, health / maxHealth); // Catch chance increases as health decreases

    public override bool tryCatch()
    {
        bool success = Random.value < CatchChance;
        Debug.Log(success ? "Catch successful!" : "Catch failed!");
        if (success)
        {
            // Handle successful catch logic here (e.g., remove from game, add to player's collection, etc.)
            SaveManager.Instance.RecordCatch(SaveManager.Instance.CurrentSaveId, EchoId); // Record the catch in the save manager
            PlacementManager.Instance.AddEcho(EchoId); // Add the echo to the player's collection
            NotifyDespawn(); // Notify that this enemy is despawning
            Destroy(gameObject); // For now just destroys the game object, but will be replaced
        }
        return success;
    }
}
