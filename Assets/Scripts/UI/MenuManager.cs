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

    private void Start()
    {
        //Used when pressing next level or retry level so it skips the main menu screen and goes straight to the loadout screen
        if (!string.IsNullOrEmpty(PendingLoadout.SceneName))
        {
            string sceneName = PendingLoadout.SceneName;
            PendingLoadout.SceneName = null;
            mainMenu.SetActive(false);
            loadoutManager.Open(sceneName);  
        }
    }

    public void OnCollectionButton()
    {
        levelMenu.SetActive(false);
        collectionPanel.SetActive(true);
    }

    public void OnStartGameButton()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(true);
    }

    public void OnSettingsButton()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void OnBack()
    {
        levelMenu.SetActive(false);
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void OnCollectionBack()
    {
        levelMenu.SetActive(true);
        collectionPanel.SetActive(false);
    }

    public void OnFusionBack()
    {
        collectionPanel.SetActive(true);
        fusionPanel.SetActive(false);
    }

    public void OnFusionButton()
    {
        collectionPanel.SetActive(false);
        fusionPanel.SetActive(true);
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}
