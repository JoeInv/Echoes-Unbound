using Unity.VectorGraphics;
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
        public Sprite levelImage;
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

    public LevelButton GetLevelButton(string sceneName)
    {
        return System.Array.Find(levelButtons,lb => lb.sceneName == sceneName);
    }
    public void LoadLevel(string sceneName)
    {
        AudioManager.Instance.ButtonSFX();
        levelSelectPanel.SetActive(false);
        LevelButton matched = GetLevelButton(sceneName);
        int levelNumber = matched != null ? matched.levelNumber : 0;
        Sprite levelImage = matched != null ? matched.levelImage : null;
        loadoutManager.Open(sceneName, levelNumber, levelImage);
    }
}
