using System;
using TMPro;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public const int MaxUpgradeLevel = 4;

    [Header("Config")]
    public float fireInterval = 5.0f;
    public float clickTimeValue = 1.0f;
    public Transform projectilePrefab;

    public TextMeshProUGUI countdownText;
    [SerializeField] private SpriteRenderer accentRenderer;
    
    public event Action<Cannon> Upgraded;

    private float timer;
    private float initialFireInterval;
    [SerializeField] private int upgradeLevel;

    public int UpgradeLevel => upgradeLevel;
    public bool IsMaxed => upgradeLevel >= MaxUpgradeLevel;
    public Color AccentColor => accentRenderer != null ? accentRenderer.color : Color.white;

    private void Awake()
    {
        if (accentRenderer == null) accentRenderer = GetComponent<SpriteRenderer>();
        initialFireInterval = fireInterval;
        upgradeLevel = Mathf.Clamp(upgradeLevel, 0, MaxUpgradeLevel);
        ApplyUpgradeStats();

        timer = fireInterval;
        if (countdownText != null) countdownText.text = (Mathf.CeilToInt(timer)).ToString();
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Fire();
            timer = fireInterval;
        }
        
        if (countdownText != null) countdownText.text = (Mathf.CeilToInt(timer)).ToString();
    }
    
    private void Fire()
    {
        Instantiate(projectilePrefab, transform.position, Quaternion.identity, transform);
    }

    public void OnClick()
    {
        timer -= clickTimeValue;
        // let update handle fire
    }

    public int GetNextUpgradeCost()
    {
        if (IsMaxed) return 0;
        return Mathf.RoundToInt(20f * Mathf.Pow(1.7f, upgradeLevel));
    }

    public bool TryUpgrade()
    {
        if (IsMaxed) return false;
        if (GameStateManager.Instance != null && GameStateManager.Instance.IsEnded) return false;

        int cost = GetNextUpgradeCost();
        if (CurrencyManager.Instance == null) return false;
        if (!CurrencyManager.Instance.TrySpend(cost)) return false;

        upgradeLevel++;
        ApplyUpgradeStats();
        Upgraded?.Invoke(this);
        return true;
    }

    private void ApplyUpgradeStats()
    {
        fireInterval = Mathf.Max(1f, initialFireInterval - upgradeLevel);
        timer = Mathf.Min(timer, fireInterval);
    }
}
