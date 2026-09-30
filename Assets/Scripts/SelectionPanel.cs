using TMPro;
using UnityEngine;

public class SelectionPanel : MonoBehaviour
{
    [SerializeField] private SelectionIndicator selectionIndicator;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text nameText;

    private void Update()
    {
        // Update the selection panel based on the currently selected enemy
        RobotBase selected = selectionIndicator.SelectedEnemy;

        if (selected == null)
        {
            panel.SetActive(false);
            return;
        }
        
        panel.SetActive(true);
        healthText.text = $"Health: {selected.CurrentHealth:0} / {selected.MaxHealth:0}";
    }
}
