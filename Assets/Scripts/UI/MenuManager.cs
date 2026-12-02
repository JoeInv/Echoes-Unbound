using UnityEngine;

//This script is the main menu manager and has the behavior for a lot of buttons
public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject levelMenu;
    [SerializeField] private GameObject collectionPanel;
    [SerializeField] private GameObject fusionPanel;
    [SerializeField] private LoadoutManager loadoutManager;
    [SerializeField] private LevelManager levelManager;

    private void Start()
    {
        //Used when pressing next level or retry level so it skips the main menu screen and goes straight to the loadout screen
        if (!string.IsNullOrEmpty(PendingLoadout.SceneName))
        {
            string sceneName = PendingLoadout.SceneName;
            PendingLoadout.SceneName = null;
            mainMenu.SetActive(false);
            LevelManager.LevelButton matched = levelManager.GetLevelButton(sceneName);
            int levelNumber = matched != null ? matched.levelNumber : 0;
            Sprite levelImage = matched != null ? matched.levelImage : null;
            loadoutManager.Open(sceneName, levelNumber, levelImage);  
        }
    }

    public void OnCollectionButton()
    {
        levelMenu.SetActive(false);
        collectionPanel.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnStartGameButton()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnSettingsButton()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnBack()
    {
        levelMenu.SetActive(false);
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnCollectionBack()
    {
        levelMenu.SetActive(true);
        collectionPanel.SetActive(false);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnFusionBack()
    {
        collectionPanel.SetActive(true);
        fusionPanel.SetActive(false);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnFusionButton()
    {
        collectionPanel.SetActive(false);
        fusionPanel.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}
