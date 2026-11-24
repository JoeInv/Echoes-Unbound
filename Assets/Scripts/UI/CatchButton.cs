using UnityEngine;
using UnityEngine.UI;

//This script is for the catch button. When a user selects a wild echo they have the ability to press the catch button 
public class CatchButton : MonoBehaviour
{
    [SerializeField] private SelectionIndicator selectionIndicator;
    [SerializeField] private Button catchButtonUI;
    [SerializeField] private EchoCatalog catalog;
    [SerializeField] private CatchResult catchResultPanel;
    
    void Update()
    {
        RobotBase selectedEnemy = selectionIndicator.Selected as RobotBase;
        catchButtonUI.interactable = selectedEnemy != null && selectedEnemy.isCatchable;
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
            catchResultPanel.ShowCatch(entry.name, entry.icon);
        }
    }
}
