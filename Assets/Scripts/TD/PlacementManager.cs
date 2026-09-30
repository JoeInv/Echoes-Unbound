using System.Collections.Generic;
using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    [SerializeField] private List<EchoLoadout> echoLoadouts;
    [SerializeField] private float clickRadius = 0.5f;
    private int selectedIndex = -1;
    private void Update()
    {
        HandleSelection();
        HandlePlacement();
    }

    // Handles the selection of an Echo based on number key input (Will change to UI buttons in the future)
    private void HandleSelection()
    {
        for (int i = 0; i < echoLoadouts.Count && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
               SelectEcho(i);
            }
        }
    }

    // Selects an Echo for placement if available
    private void SelectEcho(int index)
    {
        EchoLoadout loadout = echoLoadouts[index];
        if (loadout.availableCount <= 0)
        {
            Debug.Log($"No more {loadout.name} available for placement.");
            return;
        }

        selectedIndex = index;
        Debug.Log($"Selected {loadout.name} for placement.");
        ShowAvailableMarkers();
    }

    // Handles the placement of the selected Echo at the closest available PlacementSpot to the mouse position
    private void HandlePlacement()
    {
        if (selectedIndex < 0) return;
        if (!Input.GetMouseButtonDown(0)) return;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        PlacementSpot spot = FindClosestSpot(mousePosition);
        if (spot == null) return;

        PlaceEcho(spot);
    }

    // Finds the closest available PlacementSpot to the given position within the click radius
    private PlacementSpot FindClosestSpot(Vector3 position)
    {
        PlacementSpot closestSpot = null;
        float closestDistance = clickRadius * clickRadius;

        foreach (PlacementSpot spot in PlacementSpot.allSpots)
        {
            if (spot.IsOccupied) continue;

            float distance = (spot.transform.position - position).sqrMagnitude;
            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestSpot = spot;
            }
        }

        return closestSpot;
    }

    // Places the selected Echo at the specified PlacementSpot and updates the loadout count
    private void PlaceEcho(PlacementSpot spot)
    {
        EchoLoadout loadout = echoLoadouts[selectedIndex];
        Instantiate(loadout.prefab, spot.transform.position, Quaternion.identity);
        spot.MarkOccupied();
        loadout.availableCount--;
        Debug.Log($"Placed {loadout.name}. Remaining: {loadout.availableCount}");
        if (loadout.availableCount <= 0)
        {
            Debug.Log($"{loadout.name} is now out of stock.");
            selectedIndex = -1; // Deselect if out of stock
            HideMarkers();
        }
    }

    private void ShowAvailableMarkers()
    {
        foreach (PlacementSpot spot in PlacementSpot.allSpots)
        {
            spot.ShowMarker(!spot.IsOccupied);
        }
    }

    private void HideMarkers()
    {
        foreach (PlacementSpot spot in PlacementSpot.allSpots)
        {
            spot.ShowMarker(false);
        }
    }
    
}
