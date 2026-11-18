using UnityEngine;
using UnityEngine.UI;

//This script manages the level select screen and enables/disables the levels based on player progress
public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private LoadoutManager loadoutManager;

    [System.Serializable]
    public class LevelButton
    {
        public int levelNumber;
        public string sceneName;
        public Button button;
    }

    [SerializeField] private LevelButton[] levelButtons;
    private void OnEnable()
    {
        int highestLevelCompleted = SaveManager.Instance.GetHighestLevelCompleted();

        foreach(LevelButton levelButton in levelButtons)
        {
            bool unlocked = levelButton.levelNumber <= highestLevelCompleted + 1; // Unlock next level after the highest completed
            levelButton.button.interactable = unlocked;
        }
    }

    public void LoadLevel(string sceneName)
    {
        AudioManager.Instance.ButtonSFX();
        levelSelectPanel.SetActive(false);
        loadoutManager.Open(sceneName);
    }
}
