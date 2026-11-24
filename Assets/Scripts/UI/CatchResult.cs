using UnityEngine;
using UnityEngine.UI;

public class CatchResult : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image echoIcon;
    [SerializeField] private Text msgText;

    public void ShowCatch(string echoName, Sprite icon)
    {
        msgText.text = $"You caught a wild {echoName}!";
        echoIcon.sprite = icon;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnContinue()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.Instance.ButtonSFX();
    }
}
