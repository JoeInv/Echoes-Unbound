using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

//This script is used for the echo loadout hotbar in the level itself and shows the user there echo loadout where they can tap them to place them on the map
public class TowerHotbar : MonoBehaviour
{
    [SerializeField] private PlacementManager placementManager;
    [SerializeField] private GameObject echoCardPrefab;
    [SerializeField] private Transform hotbarContainer;
    private readonly List<TMP_Text> countTexts = new List<TMP_Text>();
    private readonly List<ButtonAvailbility> buttonVisuals = new List<ButtonAvailbility>();
    
    void Start()
    {
        BuildHotbar();
        placementManager.OnLoadoutAdded += HandleLoadoutAdded;
    }

    private void OnDestroy()
    {
        placementManager.OnLoadoutAdded -= HandleLoadoutAdded;
    }

    private void BuildHotbar()
    {
        IReadOnlyList<EchoLoadout> loadouts = placementManager.EchoLoadouts;
        for (int i=0; i < loadouts.Count; i++)
        {
            CreateCard(loadouts[i], i);
        }
    }

    private void HandleLoadoutAdded(EchoLoadout loadout)
    {
        CreateCard(loadout, countTexts.Count);
    }

    //Moved to its own method from BuildHotbar so that HandleLoadoutAdded can use it
    //Needed to add this so that echoes count mid-level can be added to the loadout if there is space
    private void CreateCard(EchoLoadout loadout, int index)
    {
        GameObject cardObj = Instantiate(echoCardPrefab, hotbarContainer);

        cardObj.transform.Find("Icon").GetComponent<Image>().sprite = loadout.icon;
        cardObj.transform.Find("FusionLvl").GetComponent<TMP_Text>().text = $"Lvl {loadout.fusionLvl}";

        TMP_Text countText = cardObj.transform.Find("Count").GetComponent<TMP_Text>();
        countText.text = $"x{loadout.availableCount}";
        countTexts.Add(countText);

        Button button = cardObj.GetComponent<Button>();
        button.onClick.AddListener(() => placementManager.SelectEcho(index));

        ButtonAvailbility buttonVisual = cardObj.GetComponent<ButtonAvailbility>();
        buttonVisuals.Add(buttonVisual);
        if (buttonVisual != null) buttonVisual.SetSelected(false);
    }

    private void Update()
    {
        IReadOnlyList<EchoLoadout> loadouts = placementManager.EchoLoadouts;
        for (int i = 0; i < countTexts.Count; i++)
        {
            countTexts[i].text = $"x{loadouts[i].availableCount}";
        }

        for (int i = 0; i < buttonVisuals.Count; i++)
        {
            if (buttonVisuals[i] == null) continue;
            buttonVisuals[i].SetSelected(i == placementManager.SelectedIndex);
        }
    }
}
