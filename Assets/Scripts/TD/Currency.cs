using UnityEngine;

//This script manages the in-level currency the player uses for upgrades
public class Currency : MonoBehaviour
{
    public static Currency Instance { get; private set; }
    public int CurrentCurrency { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void AddCurrency(int amount)
    {
        CurrentCurrency += amount;
    }

    public bool SpendCurrency(int amount)
    {
        if (CurrentCurrency >= amount)
        {
            CurrentCurrency -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }
}
