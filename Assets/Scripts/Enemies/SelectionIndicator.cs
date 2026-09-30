using UnityEngine;

public class SelectionIndicator : MonoBehaviour
{
    [SerializeField] private float clickRadius = 0.5f;
    public RobotBase SelectedEnemy { get; private set; }
    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPoint.z = 0f; // Ensure the z-coordinate is zero for 2D selection
        
        RobotBase target = FindClosestEnemy(worldPoint);
        if (target != null)
        {
            SelectEnemy(target);
        }
    }

// Finds the closest enemy to the given position within the click radius
    private RobotBase FindClosestEnemy(Vector3 position)
    {
        RobotBase closestEnemy = null;
        float closestDistance = clickRadius * clickRadius; // Compare squared distances for efficiency

        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            if (enemy == null || !enemy.isAlive) continue;

            float distance = (enemy.transform.position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

// Selects the given enemy and updates the selection indicator
    private void SelectEnemy(RobotBase enemy)
    {
        if (SelectedEnemy == enemy) return; // Already selected

        SelectedEnemy?.SetSelectionIndicator(false);
        SelectedEnemy = enemy;
        SelectedEnemy.SetSelectionIndicator(true);
    }
}
