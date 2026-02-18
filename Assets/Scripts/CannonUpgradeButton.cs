using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CannonUpgradeButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Cannon cannon;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Image colorImage;

    private bool isSubscribed;

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (priceText == null) priceText = GetComponentInChildren<TextMeshProUGUI>(true);
        if (colorImage == null)
        {
            if (button != null) colorImage = button.image;
            if (colorImage == null) colorImage = GetComponent<Image>();
        }

        if (cannon == null) cannon = ResolveCannonByColor();

        if (button != null)
        {
            button.onClick.AddListener(Upgrade);
        }
    }

    private void OnEnable()
    {
        Subscribe();
        Refresh();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    public void Upgrade()
    {
        if (cannon == null) return;
        cannon.TryUpgrade();
        Refresh();
    }

    // Usato solo se vuoi collegare l'evento dal Button nell'Inspector
    public void OnClickEditor()
    {
        Upgrade();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null) return;
        if (eventData.button != PointerEventData.InputButton.Left) return;
        Upgrade();
    }

    private void OnMouseDown()
    {
        Upgrade();
    }

    private void Refresh()
    {
        if (cannon == null) return;

        RefreshColor();

        if (cannon.IsMaxed)
        {
            if (button != null) button.interactable = false;
            if (priceText != null) priceText.text = "MAX";
            return;
        }

        int cost = cannon.GetNextUpgradeCost();
        bool canAfford = CurrencyManager.Instance != null && CurrencyManager.Instance.CanAfford(cost);
        bool ended = GameStateManager.Instance != null && GameStateManager.Instance.IsEnded;

        if (button != null) button.interactable = canAfford && !ended;
        if (priceText != null) priceText.text = cost.ToString();
    }

    private void RefreshColor()
    {
        if (colorImage == null) return;
        if (cannon == null) return;

        Color c = cannon.AccentColor;
        c.a = colorImage.color.a;
        colorImage.color = c;
    }

    private void Subscribe()
    {
        if (isSubscribed) return;
        isSubscribed = true;

        if (cannon == null) cannon = ResolveCannonByColor();

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.CoinsChanged += HandleCoinsChanged;
        }

        if (cannon != null)
        {
            cannon.Upgraded += HandleCannonUpgraded;
        }
    }

    private void Unsubscribe()
    {
        if (!isSubscribed) return;
        isSubscribed = false;

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.CoinsChanged -= HandleCoinsChanged;
        }

        if (cannon != null)
        {
            cannon.Upgraded -= HandleCannonUpgraded;
        }
    }

    private void HandleCoinsChanged(int _)
    {
        Refresh();
    }

    private void HandleCannonUpgraded(Cannon _)
    {
        Refresh();
    }

    private Cannon ResolveCannonByColor()
    {
        Color? target = null;
        if (colorImage != null) target = colorImage.color;
        if (target == null && priceText != null) target = priceText.color;
        if (target == null) return null;

        var cannons = FindObjectsByType<Cannon>(FindObjectsSortMode.None);
        if (cannons == null || cannons.Length == 0) return null;

        Cannon best = null;
        float bestScore = float.PositiveInfinity;

        Color t = target.Value;
        t.a = 1f;

        foreach (var c in cannons)
        {
            if (c == null) continue;
            Color cc = c.AccentColor;
            cc.a = 1f;

            float dr = cc.r - t.r;
            float dg = cc.g - t.g;
            float db = cc.b - t.b;
            float score = dr * dr + dg * dg + db * db;

            if (score < bestScore)
            {
                bestScore = score;
                best = c;
            }
        }

        return best;
    }
}

