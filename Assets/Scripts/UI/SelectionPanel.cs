using TMPro;
using UnityEngine;
using UnityEngine.UI;

//This script controls the selection panel that pops up when selecting an echo or enemy and shows stats/info that has to do with the selection
public class SelectionPanel : MonoBehaviour
{
    [SerializeField] private SelectionIndicator selectionIndicator;
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject hotbarPanel;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text nameText;

    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject pickupButton;
    [SerializeField] private GameObject catchButton;
    [SerializeField] private GameObject warning;
    [SerializeField] private Button damageUpgradeButton;
    [SerializeField] private Button rangeUpgradeButton;
    [SerializeField] private Button attackSpeedUpgradeButton;
    [SerializeField] private TMP_Text damageUpgradeText;
    [SerializeField] private TMP_Text rangeUpgradeText;
    [SerializeField] private TMP_Text attackSpeedUpgradeText;
    private void Update()
    {
        // Update the selection panel based on the currently selected enemy
        RobotBase selectedEnemy = selectionIndicator.Selected as RobotBase;
        EchoBase selectedEcho = selectionIndicator.Selected as EchoBase;
        if (selectedEnemy != null)
        {
            ShowEnemyInfo(selectedEnemy);
        }
        else if (selectedEcho != null)
        {
            ShowEchoInfo(selectedEcho);
        }
        else
        {
            hotbarPanel.SetActive(true);
            panel.SetActive(false); // Hide the panel if nothing is selected
            upgradePanel.SetActive(false); // Hide the upgrade panel if nothing is selected
        }
    }

    private void ShowEnemyInfo(RobotBase enemy)
    {
        nameText.text = enemy.enemyName;
        healthText.enabled = true;
        hotbarPanel.SetActive(false);
        pickupButton.SetActive(false);
        upgradePanel.SetActive(false); // Hide upgrade panel for enemies
        panel.SetActive(true);
        catchButton.SetActive(true);
        healthText.text = $"HP: {enemy.CurrentHealth:0} / {enemy.MaxHealth:0}";
    }

    private void ShowEchoInfo(EchoBase echo)
    {
        hotbarPanel.SetActive(false);
        nameText.text = echo.echoName;
        healthText.enabled = false; // Hide health text for echoes
        upgradePanel.SetActive(true); // Show upgrade panel for echoes
        panel.SetActive(true);
        catchButton.SetActive(false);
        pickupButton.SetActive(true);
        UpdateUpgradeInfo(echo, EchoBase.UpgradeType.Damage, damageUpgradeButton, damageUpgradeText);
        UpdateUpgradeInfo(echo, EchoBase.UpgradeType.Range, rangeUpgradeButton, rangeUpgradeText);
        UpdateUpgradeInfo(echo, EchoBase.UpgradeType.AttackSpeed, attackSpeedUpgradeButton, attackSpeedUpgradeText);

    }

    private void UpdateUpgradeInfo(EchoBase echo, EchoBase.UpgradeType type, Button upgradeButton, TMP_Text label)
    {
        
       if (echo.IsMaxedOut(type))
        {
            label.text = "MAX";
            upgradeButton.interactable = false;
        }
        else
        {
            int cost = echo.GetNextUpgradeCost(type);
            float currentValue = echo.GetCurrentValue(type);
            float nextValue = echo.GetBonusValue(type);
            label.text = $"${cost} - {currentValue:0.0} -> {nextValue:0.0}";
            upgradeButton.interactable = Currency.Instance.CurrentCurrency >= cost;
        }
    
    }
    
    public void OnDamageUpgradePressed()
    {
        TryUpgrade(EchoBase.UpgradeType.Damage);
        AudioManager.Instance.ButtonSFX();
    }
    public void OnRangeUpgradePressed()
    {
        TryUpgrade(EchoBase.UpgradeType.Range);
        AudioManager.Instance.ButtonSFX();
    }
    public void OnAttackSpeedUpgradePressed() 
    {
        TryUpgrade(EchoBase.UpgradeType.AttackSpeed);
        AudioManager.Instance.ButtonSFX();
    }

    private void TryUpgrade(EchoBase.UpgradeType type)
    {
        EchoBase selectedEcho = selectionIndicator.Selected as EchoBase;
        if (selectedEcho == null) return;
        selectedEcho.TryUpgrade(type);
    }

    public void OnCloseButtonPressed()
    {
        hotbarPanel.SetActive(true);
        catchButton.SetActive(false);
        pickupButton.SetActive(false);
        selectionIndicator.Deselect();
        panel.SetActive(false);
        upgradePanel.SetActive(false);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnPickUpPressed()
    {
        EchoBase selectedEcho = selectionIndicator.Selected as EchoBase;
        if (selectedEcho == null) return;

        selectionIndicator.Deselect();
        panel.SetActive(false);
        warning.SetActive(false);
        upgradePanel.SetActive(false);
        PlacementManager.Instance.PickUpEcho(selectedEcho);
        AudioManager.Instance.ButtonSFX();
    }

    public void showWarning()
    {
        warning.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void cancelPickUp()
    {
        warning.SetActive(false);
        AudioManager.Instance.ButtonSFX();
    }
}
