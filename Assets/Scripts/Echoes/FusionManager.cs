using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//This script is used to control the fusion screen and fusions for the echoes
//The player can open this from the collection menu and then choose 2 of the same echoes (for now) to fuse which gives them a permanent buff
public class FusionManager : MonoBehaviour
{
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private GameObject echoCardPrefab;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private GameObject slotA;
    [SerializeField] private GameObject slotB;
    [SerializeField] private Button fuseButton;

    private Image slotAIcon;
    private Image slotBIcon;
    private TMP_Text slotAName;
    private TMP_Text slotBName;

    private PlayerEchoes slotAEcho;
    private PlayerEchoes slotBEcho;

    private void Awake()
    {
        slotAIcon = slotA.transform.Find("Icon").GetComponent<Image>();
        slotAName = slotA.transform.Find("Name").GetComponent<TMP_Text>();
        slotBIcon = slotB.transform.Find("Icon").GetComponent<Image>();
        slotBName = slotB.transform.Find("Name").GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        slotAEcho = null;
        slotBEcho = null;
        RefreshSlots();
        UpdateFuseButton();
        BuildFusionList();
    }

    private void BuildFusionList()
    {
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }

        List<PlayerEchoes> echoes = SaveManager.Instance.GetOwnedEchoes(SaveManager.Instance.CurrentSaveId);

        foreach (PlayerEchoes echo in echoes)
        {
            if (echo.fusion_lvl >= SaveManager.MaxFusionLvl) continue;

            EchoEntry entry = catalog.FindById(echo.echo_id);
            if (entry == null)
            {
                Debug.LogWarning($"No Catalog entry found for echo ID {echo.echo_id}");
                continue;
            }

            BuildCard(entry, echo);
        }

    }

        private void BuildCard(EchoEntry entry, PlayerEchoes echo)
    {
        GameObject cardObj = Instantiate(echoCardPrefab, cardContainer);
        cardObj.transform.Find("Icon").GetComponent<Image>().sprite = entry.icon;
        cardObj.transform.Find("Name").GetComponent<TMP_Text>().text = entry.name;
        cardObj.transform.Find("FusionLvl").GetComponent<TMP_Text>().text = $"Lvl {echo.fusion_lvl}";
        cardObj.transform.Find("Count").GetComponent<TMP_Text>().text = $"x{echo.echo_count}";

        Button button = cardObj.GetComponent<Button>();
        button.interactable = echo.echo_count >= 2;
        button.onClick.AddListener(() => OnCardClicked(echo));
    }

    private void OnCardClicked(PlayerEchoes echo)
    {
        AudioManager.Instance.ButtonSFX();
        if (slotAEcho == null)
        {
            slotAEcho = echo;
        }
        else if (slotBEcho == null)
        {
            slotBEcho = echo;
        }
        else
        {
            return;
        }

        RefreshSlots();
        UpdateFuseButton();
    }

    public void OnSlotAClicked()
    {
        AudioManager.Instance.ButtonSFX();
        slotAEcho = null;
        RefreshSlots();
        UpdateFuseButton();
    }

    public void OnSlotBClicked()
    {
        AudioManager.Instance.ButtonSFX();
        slotBEcho = null;
        RefreshSlots();
        UpdateFuseButton();
    }

    private void RefreshSlots()
    {
        SetSlotVisual(slotAIcon, slotAName, slotAEcho);
        SetSlotVisual(slotBIcon, slotBName, slotBEcho);
    }

    private void SetSlotVisual(Image icon, TMP_Text name, PlayerEchoes echo)
    {
        if (echo == null)
        {
            icon.enabled = false;
            name.text = "Empty";
            return;
        }

        EchoEntry entry = catalog.FindById(echo.echo_id);
        icon.enabled = true;
        icon.sprite = entry.icon;
        name.text = $"{entry.name} (Lvl {echo.fusion_lvl})";
    }

    private void UpdateFuseButton()
    {
        fuseButton.interactable = slotAEcho != null && slotBEcho != null 
        && slotAEcho.echo_id == slotBEcho.echo_id
        && slotAEcho.fusion_lvl == slotBEcho.fusion_lvl;
    }

    public void OnFusePressed()
    {
        AudioManager.Instance.ButtonSFX();
        if (slotAEcho == null || slotBEcho == null) return;
        if (slotAEcho.echo_id != slotBEcho.echo_id || slotAEcho.fusion_lvl != slotBEcho.fusion_lvl) return;

        bool success = SaveManager.Instance.TryFuse(SaveManager.Instance.CurrentSaveId, slotAEcho.echo_id, slotAEcho.fusion_lvl);
        if (success)
        {
            slotAEcho = null;
            slotBEcho = null;
            RefreshSlots();
            UpdateFuseButton();
            BuildFusionList();
        }
    }
}
