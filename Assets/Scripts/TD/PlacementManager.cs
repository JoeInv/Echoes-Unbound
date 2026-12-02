using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//This script handles the placement of echoes from the users loadout, aswell as hidding the bomb and freeze button
public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance { get; private set; }
    [SerializeField] private List<EchoLoadout> echoLoadouts = new List<EchoLoadout>();
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private float clickRadius = 1f;
    [SerializeField] private GameObject bombButton;
    [SerializeField] private GameObject freezeButton;
    private int selectedIndex = -1;
    public bool IsPlacing => selectedIndex >= 0;
    public int SelectedIndex => selectedIndex;
    public IReadOnlyList<EchoLoadout> EchoLoadouts => echoLoadouts;
    public event System.Action<EchoLoadout> OnLoadoutAdded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        InitializeLoadouts();
    }

    //Adds a caught echo to the players loadout for the level, if they already have the echo it adds 1 to the count, and if its a brand new echo (caught during the lvl and not in loadout),
    //then it adds it to the loadout if a slot is available
    public void AddEcho(int echoId)
    {
        EchoLoadout loadout = echoLoadouts.Find(l => l.prefab.EchoId == echoId && l.fusionLvl == 1);
        //If the echo is already in the loadout add 1 to the count
        if (loadout != null)
        {
            loadout.availableCount++;
            return;
        }

        //If the loadout is already full return because it can't be added
        if (echoLoadouts.Count >= SaveManager.MaxLoadoutSlots)
        {
            return;
        }

        EchoEntry entry = catalog.FindById(echoId);
        if (entry == null)
        {
            return;
        }

        EchoLoadout newLoadout = new EchoLoadout
        {
            name = entry.name,
            prefab = entry.prefab,
            icon = entry.icon,
            fusionLvl = 1,
            echoId = echoId,
            availableCount = 1
        };
        echoLoadouts.Add(newLoadout);
        OnLoadoutAdded?.Invoke(newLoadout);
    }

    private void Update()
    {
        HandleSelection();
        HandlePlacement();
    }

    private void InitializeLoadouts()
    {
        foreach (SelectedEcho selected in LoadoutSelection.selected)
        {
            EchoEntry entry = catalog.FindById(selected.echoId);
            if (entry == null)
            {
                continue;
            }

            echoLoadouts.Add(new EchoLoadout
            {
                name = entry.name,
                prefab = entry.prefab,
                icon = entry.icon,
                echoId = selected.echoId,
                fusionLvl = selected.fusionLvl,
                availableCount = selected.count
            });
        }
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
    public void SelectEcho(int index)
    {
        AudioManager.Instance.ButtonSFX();

        if (selectedIndex == index)
        {
            selectedIndex = -1; // Deselect if the same button is pressed again
            HideMarkers();
            return;
        }

        EchoLoadout loadout = echoLoadouts[index];
        if (loadout.availableCount <= 0)
        {
            return;
        }

        selectedIndex = index;
        ShowAvailableMarkers();
    }

    // Handles the placement of the selected Echo at the closest available PlacementSpot to the mouse position
    private void HandlePlacement()
    {
        if (selectedIndex < 0) return;
        if (!TapInput.TryGetTap(out Vector2 screenPos, out int pointerId)) return;
        if (EventSystem.current.IsPointerOverGameObject(pointerId)) return; // Prevent placement when clicking on UI

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(screenPos);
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
        EchoBase placed = Instantiate(loadout.prefab, spot.transform.position, Quaternion.identity);
        placed.occupiedSpot = spot;
        placed.SetFusionLevel(loadout.fusionLvl);
        spot.MarkOccupied();
        loadout.availableCount--;
        Debug.Log($"Placed {loadout.name}. Remaining: {loadout.availableCount}");
        selectedIndex = -1; // Deselect if out of stock
        HideMarkers();
    }

    //Allows the player to pickup an already placed echo and add it back to their loadout
    public void PickUpEcho(EchoBase echo)
    {
        EchoLoadout loadout = echoLoadouts.Find(l => l.prefab.EchoId == echo.EchoId);
        if (loadout != null)
        {
            loadout.availableCount++;
        }
        
        if (echo.occupiedSpot != null)
        {
            echo.occupiedSpot.IsFree();
        }

        Destroy(echo.gameObject);
    }

    //Shows the available spots the echo can be placed and hides the bomb & freeze button
    private void ShowAvailableMarkers()
    {
        bombButton.SetActive(false);
        freezeButton.SetActive(false);
        foreach (PlacementSpot spot in PlacementSpot.allSpots)
        {
            spot.ShowMarker(!spot.IsOccupied);
        }
    }

    //Hides the available spots the echo can be placed and shows the bomb & freeze button
    private void HideMarkers()
    {
        bombButton.SetActive(true);
        bool freezeUnlocked = SaveManager.Instance.IsAbilityUnlocked(SaveManager.Instance.CurrentSaveId, SaveManager.FreezeAbilityId);
        freezeButton.SetActive(freezeUnlocked);
        foreach (PlacementSpot spot in PlacementSpot.allSpots)
        {
            spot.ShowMarker(false);
        }
    }
    
}
