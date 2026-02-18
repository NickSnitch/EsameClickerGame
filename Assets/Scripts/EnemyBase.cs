using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 3f;
    public int maxHp = 3;
    public int coinsOnDeath = 5;

    [Header("Components")]
    public SpriteRenderer spriteRenderer;

    private int currentHp;

    protected virtual void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        if (!TryGetComponent<Collider2D>(out _))
        {
            var col = gameObject.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
        }

        if (!TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    protected virtual void Start()
    {
        currentHp = maxHp;
    }

    protected virtual void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            Invoke(nameof(ResetColor), 0.1f);
        }

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void ResetColor()
    {
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
    }

    protected virtual void Die()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.AddCoins(coinsOnDeath);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider2D other)
    {
        if (other == null) return;

        if (other.CompareTag("Projectile"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
            return;
        }

        if (other.CompareTag("GameOverZone"))
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.GameOver();
            }
            else
            {
                Debug.Log("GAME OVER!");
                Time.timeScale = 0f;
            }
        }
    }
}

