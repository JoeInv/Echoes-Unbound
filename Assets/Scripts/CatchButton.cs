using UnityEngine;
using UnityEngine.UI;

public class CatchButton : MonoBehaviour
{
    [SerializeField] private SelectionIndicator selectionIndicator;
    [SerializeField] private Button catchButtonUI;

    void Update()
    {
        RobotBase selectedEnemy = selectionIndicator.SelectedEnemy;
        catchButtonUI.interactable = selectedEnemy != null && selectedEnemy.isCatchable;
    }

    public void OnCatchButtonPressed()
    {
        RobotBase selected = selectionIndicator.SelectedEnemy;
        if (selected == null || !selected.isCatchable) return;

        selected.tryCatch();
    }
}
