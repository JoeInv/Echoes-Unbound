using UnityEngine;
using UnityEngine.SceneManagement;

//This script handles the win/lose flow and listens to OnWavesCompleted and OnLivesDepleted to figure out whether the player has won or lost the level and what to trigger
public class LevelComplete : MonoBehaviour
{
    [SerializeField] private string nextLevelScene;
    private string mainMenuScene = "MainMenu";
    [SerializeField] private Spawner spawner;
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject pauseButton;

    private bool levelEnded; //A guard so nothing double fires when a level is completed
    private void OnEnable()
    {
        spawner.OnAllWavesCompleted += HandleLevelComplete;
        Lives.Instance.OnLivesDepleted += HandleLevelFailed;
    }

    private void OnDisable()
    {
        spawner.OnAllWavesCompleted -= HandleLevelComplete;
        Lives.Instance.OnLivesDepleted -= HandleLevelFailed;
    }

    private void HandleLevelComplete()
    {
        if (levelEnded) return;
        levelEnded = true;
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.WinSFX();
        Debug.Log($"Level {levelNumber} completed!");
        SaveManager.Instance.CompleteLevel(levelNumber);
       
       //Completeing lvl 1 unlocks the freeze ability to be used (will likely change down the line)
       if (levelNumber == 1)
        {
            SaveManager.Instance.UnlockAbility(SaveManager.Instance.CurrentSaveId, SaveManager.FreezeAbilityId);
        }

        if (winPanel != null) winPanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
    }

    private void HandleLevelFailed()
    {
        if (levelEnded) return;
        levelEnded = true;

        Debug.Log("Level failed");
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.LoseSFX();
        if (losePanel != null) losePanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
    }

    //Allows the user to go to loadout screen before moving onto the next level
    public void OnNextLevelButton()
    {
        AudioManager.Instance.ButtonSFX();
        PendingLoadout.SceneName = nextLevelScene;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void OnPlayAgainButton()
    {
        AudioManager.Instance.ButtonSFX();
        PendingLoadout.SceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void OnMainMenuButton()
    {
        AudioManager.Instance.ButtonSFX();
        PendingLoadout.SceneName = null;
        SceneManager.LoadScene(mainMenuScene);
    }
}
