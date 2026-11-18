using UnityEngine;
using TMPro;

//This script is for the currency counter to show the players current currency amount
public class CurrencyCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text currencyText;
    void Update()
    {
        currencyText.text = $"{Currency.Instance.CurrentCurrency}";
    }
}
