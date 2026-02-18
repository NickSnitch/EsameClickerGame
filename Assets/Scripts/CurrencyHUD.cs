using TMPro;
using UnityEngine;

public class CurrencyHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsText;

    private void Awake()
    {
        if (coinsText == null) coinsText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.CoinsChanged += OnCoinsChanged;
            OnCoinsChanged(CurrencyManager.Instance.Coins);
        }
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.CoinsChanged -= OnCoinsChanged;
        }
    }

    private void OnCoinsChanged(int coins)
    {
        if (coinsText != null) coinsText.text = coins.ToString();
    }
}

