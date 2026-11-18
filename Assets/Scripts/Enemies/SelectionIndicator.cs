using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionIndicator : MonoBehaviour
{
    [SerializeField] private float clickRadius = 0.5f;
    public IsSelectable Selected { get; private set; }

    //On tap finds the nearest echo or enemy within clickRadius and selects it
    void Update()
    {
        if (PlacementManager.Instance.IsPlacing) return; // Don't allow selection while placing an echo
        if (!TapInput.TryGetTap(out Vector2 screenPos, out int pointerId)) return;
        if (EventSystem.current.IsPointerOverGameObject(pointerId)) return; // Prevent selection when clicking on UI
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(screenPos);
        worldPoint.z = 0f; // Ensure the z-coordinate is zero for 2D selection
        
        IsSelectable target = FindClosestEnemy(worldPoint);
        if (target != null)
        {
            Select(target);
        }
    }

    public void Deselect()
    {
        Selected?.SetSelectionIndicator(false);
        Selected = null;
    }

// Finds the closest selectable object (RobotBase or EchoBase) to the given position within the click radius
    private IsSelectable FindClosestEnemy(Vector3 position)
    {
        IsSelectable closestSelectable = null;
        float closestDistance = clickRadius * clickRadius; // Compare squared distances for efficiency

        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            if (enemy == null || !enemy.isAlive) continue;

            float distance = (enemy.transform.position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestSelectable = enemy;
            }
        }

        foreach (EchoBase echo in EchoBase.ActiveEchoes)
        {
            if (echo == null) continue;

            float distance = (echo.transform.position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestSelectable = echo;
            }
        }

        return closestSelectable;
    }

// Selects the given selectable object, updating the selection indicator accordingly
    private void Select(IsSelectable selectable)
    {
        AudioManager.Instance.ButtonSFX();
        if (Selected == selectable) return; // Already selected

        Selected?.SetSelectionIndicator(false);
        Selected = selectable;
        Selected?.SetSelectionIndicator(true);
    }
}
