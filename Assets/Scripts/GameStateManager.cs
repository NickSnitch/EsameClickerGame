using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [Header("Config")]
    [SerializeField] private Cannon[] cannons;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    public bool IsEnded { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (cannons != null)
        {
            foreach (var cannon in cannons)
            {
                if (cannon == null) continue;
                cannon.Upgraded += OnCannonUpgraded;
            }
        }

        CheckWin();
    }

    private void OnDestroy()
    {
        if (cannons != null)
        {
            foreach (var cannon in cannons)
            {
                if (cannon == null) continue;
                cannon.Upgraded -= OnCannonUpgraded;
            }
        }
    }

    private void OnCannonUpgraded(Cannon _)
    {
        CheckWin();
    }

    private void CheckWin()
    {
        if (IsEnded) return;
        if (cannons == null || cannons.Length == 0) return;

        for (int i = 0; i < cannons.Length; i++)
        {
            if (cannons[i] == null) return;
            if (!cannons[i].IsMaxed) return;
        }

        Win();
    }

    public void GameOver()
    {
        if (IsEnded) return;
        IsEnded = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Win()
    {
        if (IsEnded) return;
        IsEnded = true;

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}

