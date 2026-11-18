using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject quitWarning;
    private const string mainMenu = "MainMenu";

    public void OnPausePressed()
    {
        settingsPanel.SetActive(true);
        Time.timeScale = 0f;
        AudioManager.Instance.ButtonSFX();
    }

    public void OnBackPressed()
    {
        settingsPanel.SetActive(false);
        quitWarning.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.Instance.ButtonSFX();
    }

    public void OnQuitPressed()
    {
        quitWarning.SetActive(true);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnCancelQuit()
    {
        quitWarning.SetActive(false);
        AudioManager.Instance.ButtonSFX();
    }

    public void OnConfirmQuit()
    {
        Time.timeScale = 1f;
        AudioManager.Instance.ButtonSFX();
        SceneManager.LoadScene(mainMenu);
    }
}
