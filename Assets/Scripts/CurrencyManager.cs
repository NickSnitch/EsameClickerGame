using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    public event Action<int> CoinsChanged;

    [field: SerializeField] public int Coins { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateIfMissing()
    {
        if (Instance != null) return;

        var existing = FindFirstObjectByType<CurrencyManager>();
        if (existing != null)
        {
            Instance = existing;
            return;
        }

        var go = new GameObject(nameof(CurrencyManager));
        DontDestroyOnLoad(go);
        go.AddComponent<CurrencyManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Notify();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        Notify();
    }

    public bool CanAfford(int cost) => cost >= 0 && Coins >= cost;

    public bool TrySpend(int cost)
    {
        if (cost < 0) return false;
        if (!CanAfford(cost)) return false;

        Coins -= cost;
        Notify();
        return true;
    }

    private void Notify()
    {
        CoinsChanged?.Invoke(Coins);
    }
}

