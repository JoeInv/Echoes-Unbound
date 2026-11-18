using TMPro;
using UnityEngine;


//This script controls the lives counter that appears in game and keeps it up to date
public class LivesCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text livesText;
    public void UpdateLives()
    {
        livesText.text = $"Lives: {Lives.Instance.CurrentLives}";
    }
}
