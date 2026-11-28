using UnityEngine;
using UnityEngine.UI;

//This script is for the catch button. When a user selects a wild echo they have the ability to press the catch button 
public class CatchButton : MonoBehaviour
{
    [SerializeField] private SelectionIndicator selectionIndicator;
    [SerializeField] private Button catchButtonUI;
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private CatchResult catchResultPanel;
    [SerializeField] private AudioClip failSound;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private ButtonAvailbility catchVisual;
    [SerializeField] private float catchCooldown = 5f;
    private float cooldownTimer = 0f;
    private bool CooldownReady => cooldownTimer <= 0f;
    private float CooldownProgress => 1f - Mathf.Clamp01(cooldownTimer / catchCooldown);

    void Update()
    {
        if (cooldownTimer > 0f) 
        { 
            cooldownTimer -= Time.deltaTime;
        }

        if (catchVisual != null)
        {
            catchVisual.SetProgress(CooldownProgress);
        }
        RobotBase selectedEnemy = selectionIndicator.Selected as RobotBase;
        bool hasValidTarget = selectedEnemy != null && selectedEnemy.isCatchable;
        catchButtonUI.interactable = hasValidTarget && CooldownReady;
    }

    public void OnCatchButtonPressed()
    {
        AudioManager.Instance.ButtonSFX();
        RobotBase selectedEnemy = selectionIndicator.Selected as RobotBase;
        if (selectedEnemy == null || !selectedEnemy.isCatchable) return;

        EchoEnemyBase echoEnemy = selectedEnemy as EchoEnemyBase;
        EchoEntry entry = echoEnemy != null ? catalog.FindById(echoEnemy.EchoId) : null;

        bool caught = selectedEnemy.tryCatch();
        if (caught && entry != null)
        {
            AudioManager.Instance.PlaySFX(successSound);
            cooldownTimer = catchCooldown;
            catchResultPanel.ShowCatch(entry.name, entry.icon);
        }
        else
        {
            AudioManager.Instance.PlaySFX(failSound);
            cooldownTimer = catchCooldown;
        }
    }
}
