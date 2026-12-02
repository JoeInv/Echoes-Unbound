using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//This script is used for the loadout selection screen and allows the player to choose their loadout from their owned echoes to bring into the chosen lvl
public class LoadoutManager : MonoBehaviour
{
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private GameObject echoCard;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private Button startButton;
    [SerializeField] private GameObject levelSelect;
    [SerializeField] private Image levelPreviewImage;
    [SerializeField] private TMP_Text levelPreviewLabel;
    [SerializeField] private int maxSlots = SaveManager.MaxLoadoutSlots;
    [SerializeField] private int maxPerSlot = 3;
    private Color normalColor = Color.white;
    private Color selectedColor = new Color(0.6f, 1f, 0.6f);

    private readonly List<PlayerEchoes> selectedStacks = new List<PlayerEchoes>();
    private readonly Dictionary<PlayerEchoes, Image> cardImages = new Dictionary<PlayerEchoes, Image>();

    private string targetScene;

    private void OnEnable()
    {
        selectedStacks.Clear();
        cardImages.Clear();
        UpdateStartButton();
        BuildSelectionList();
    }

    public void Open(string sceneName, int levelNumber, Sprite levelImage)
    {
        targetScene = sceneName;
        gameObject.SetActive(true);
        if (levelPreviewImage  != null) levelPreviewImage.sprite = levelImage;
        if (levelPreviewLabel != null) levelPreviewLabel.text = $"Level {levelNumber}";
    }

    public void OnBackPressed()
    {
        AudioManager.Instance.ButtonSFX();
        gameObject.SetActive(false);
        levelSelect.SetActive(true);
    }

    private void BuildSelectionList()
    {
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }

        List<PlayerEchoes> echoes = SaveManager.Instance.GetOwnedEchoes(SaveManager.Instance.CurrentSaveId);

        foreach (PlayerEchoes echo in echoes)
        {
            EchoEntry entry = catalog.FindById(echo.echo_id);
            if (entry == null)
            {
                Debug.LogWarning($"No catalog entry found for echo ID {echo.echo_id}");
                continue;
            }
            BuildCard(entry, echo);
        }
    }

    private void BuildCard(EchoEntry entry, PlayerEchoes echo)
    {
        GameObject cardObj = Instantiate(echoCard, cardContainer);
        cardObj.transform.Find("Icon").GetComponent<Image>().sprite = entry.icon;
        cardObj.transform.Find("Name").GetComponent<TMP_Text>().text = entry.name;
        cardObj.transform.Find("FusionLvl").GetComponent<TMP_Text>().text = $"Lvl {echo.fusion_lvl}";
        cardObj.transform.Find("Count").GetComponent<TMP_Text>().text = $"x{echo.echo_count}";

        Image cardImage = cardObj.GetComponent<Image>();
        cardImage.color = normalColor;
        cardImages[echo] = cardImage;

        Button button = cardObj.GetComponent<Button>();
        button.onClick.AddListener(() => OnCardClicked(echo));    
    }

    private void OnCardClicked(PlayerEchoes echo)
    {
        AudioManager.Instance.ButtonSFX();
        //If the echo has already been chosen remove it from the loadout
        if (selectedStacks.Contains(echo))
        {
            selectedStacks.Remove(echo);
            cardImages[echo].color = normalColor;
        }
        //If the echo hasn't been selected yet add it to the loadout
        else
        {
            if (selectedStacks.Count >= maxSlots) return;
            selectedStacks.Add(echo);
            cardImages[echo].color = selectedColor;
        }

        UpdateStartButton();
    }

    private void UpdateStartButton()
    {
        startButton.interactable = selectedStacks.Count > 0;
    }

    public void OnStartPressed()
    {
        AudioManager.Instance.ButtonSFX();
        if (selectedStacks.Count == 0) return;

        LoadoutSelection.selected.Clear();
        foreach (PlayerEchoes echo in selectedStacks)
        {
            LoadoutSelection.selected.Add(new SelectedEcho
            {
               echoId = echo.echo_id,
               fusionLvl = echo.fusion_lvl,
               count = Mathf.Min(echo.echo_count, maxPerSlot) //Makes it so only 3 echos of one type can be in a loadout per lvl (Ex: I have 6 lvl 1 Bloogs, but only 3 are brought into the lvl)
            });
        }

        SceneManager.LoadScene(targetScene);
    }
}
