using System.Collections.Generic;
using TMPro;
using System.Text;
using UnityEngine.UI;
using UnityEngine;

//This script is used for the echo collection screen to show which echoes the player owns, what lvl they are, and how many of each.
//It also shows a description, stats, and the upgrades for individual echoes
public class EchoCollectionManager : MonoBehaviour
{
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private GameObject echoCardPrefab;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private GameObject detailPanel;

    private Image icon;
    private TMP_Text nameText;
    private TMP_Text fusionLvlText;
    private TMP_Text statsText;
    private TMP_Text attackText;
    private TMP_Text upgradeText;

    private void Awake()
    {
        icon = detailPanel.transform.Find("Icon").GetComponent<Image>();
        nameText = detailPanel.transform.Find("Name").GetComponent<TMP_Text>();
        fusionLvlText = detailPanel.transform.Find("FusionLvl").GetComponent<TMP_Text>();
        statsText = detailPanel.transform.Find("Stats").GetComponent<TMP_Text>();
        attackText = detailPanel.transform.Find("Attack").GetComponent<TMP_Text>();
        upgradeText = detailPanel.transform.Find("Upgrades").GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        detailPanel.SetActive(false);
        BuildCollectionList();
    }

    //Builds the collection of echoes to show based on what echoes are in the players save
    private void BuildCollectionList()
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

    //Builds the individual card for each of the echoes
    private void BuildCard(EchoEntry entry, PlayerEchoes echo)
    {
        GameObject cardObj = Instantiate(echoCardPrefab, cardContainer);
        cardObj.transform.Find("Icon").GetComponent<Image>().sprite = entry.icon;
        cardObj.transform.Find("Name").GetComponent<TMP_Text>().text = entry.name;
        cardObj.transform.Find("FusionLvl").GetComponent<TMP_Text>().text = $"Lvl {echo.fusion_lvl}";
        cardObj.transform.Find("Count").GetComponent<TMP_Text>().text = $"x{echo.echo_count}";

        Button button = cardObj.GetComponent<Button>();
        button.onClick.AddListener(() => ShowDetail(entry, echo));
    }

    //Pulls up the details panel for an individual echo showing its desc, stats, & upgrades
    private void ShowDetail(EchoEntry entry, PlayerEchoes echo)
    {
        AudioManager.Instance.ButtonSFX();
        detailPanel.SetActive(true);
        icon.sprite = entry.icon;
        nameText.text = entry.name;
        fusionLvlText.text = $"Fusion Level {echo.fusion_lvl}";
        statsText.text = FormatStats(entry.prefab);
        attackText.text = entry.prefab.AttackDesc;
        upgradeText.text = FormatUpgrades(entry.prefab);
    }

    public void OnClosePressed()
    {
        AudioManager.Instance.ButtonSFX();
        detailPanel.SetActive(false);
    }

    //Formats the stats into a readable view for the details panel
    private string FormatStats(EchoBase prefab)
    {
        float dmg = prefab.GetCurrentValue(EchoBase.UpgradeType.Damage);
        float range = prefab.GetCurrentValue(EchoBase.UpgradeType.Range);
        float cooldown = prefab.GetCurrentValue(EchoBase.UpgradeType.AttackSpeed);
        return $"DMG {dmg:0.#} | Range {range:0.#} | CD {cooldown:0.#}s";
    }

    //Formats the upgrades into a readable view for the details panel
    private string FormatUpgrades(EchoBase prefab)
    {
        StringBuilder sb = new StringBuilder();
        AppendTierLines(sb, "Damage", prefab.GetUpgrades(EchoBase.UpgradeType.Damage));
        AppendTierLines(sb, "Range", prefab.GetUpgrades(EchoBase.UpgradeType.Range));
        AppendTierLines(sb, "Cooldown", prefab.GetUpgrades(EchoBase.UpgradeType.AttackSpeed));
        return sb.ToString();
    }

    private void AppendTierLines(StringBuilder sb, string label, Upgrade[] tiers)
    {
        if (tiers == null || tiers.Length == 0) return;

        sb.Append(label).Append(": ");
        for (int i = 0; i < tiers.Length; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append($"+{tiers[i].bonus:0.##} ({tiers[i].cost}g)");
        }
        sb.AppendLine();
        sb.AppendLine();
    }

}

