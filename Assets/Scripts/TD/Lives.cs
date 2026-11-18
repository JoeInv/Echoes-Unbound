using UnityEngine;


//This script handles the players lives per level and calls the event OnLivesDepleted when all lives are gone
public class Lives : MonoBehaviour
{
    public static Lives Instance {get; private set;}
    [SerializeField] private int lives = 3;
    [SerializeField] private LivesCounter counter;
    public int CurrentLives {get; private set;}

    public event System.Action OnLivesDepleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        CurrentLives = lives;
        counter.UpdateLives();
    }

    public void LoseLife()
    {
        if (CurrentLives <= 0) return;

        CurrentLives--;
        counter.UpdateLives();
        Debug.Log($"Lost a life. Remaining Lives: {CurrentLives}");

        if (CurrentLives <= 0)
        {
            OnLivesDepleted?.Invoke();
        }
    }
}
