using UnityEngine;
using UnityEngine.Events;
public class HealthSystem : MonoBehaviour
{
    [Header("Configuración de Vida")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private bool isPlayer = false;
    [Header("Invencibilidad tras daño")]
    [SerializeField] private float invincibilityDuration = 0.5f;
    public UnityEvent<int, int> OnHealthChanged = new UnityEvent<int, int>();
    public UnityEvent OnDeath = new UnityEvent();
    public UnityEvent OnDamaged = new UnityEvent();
    private int currentHealth;
    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private SpriteRenderer cachedRenderer;
    private Color originalColor;
    private bool isDead = false;
    private float damageReduction = 0f; 
    private Rigidbody2D rb;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public float HealthPercentage => (float)currentHealth / maxHealth;
    private void Awake()
    {
        currentHealth = maxHealth;
        if (OnHealthChanged == null) OnHealthChanged = new UnityEvent<int, int>();
        if (OnDeath == null) OnDeath = new UnityEvent();
        if (OnDamaged == null) OnDamaged = new UnityEvent();
        cachedRenderer = GetComponent<SpriteRenderer>();
        if (cachedRenderer != null)
        {
            originalColor = cachedRenderer.color;
        }
        rb = GetComponent<Rigidbody2D>();
    }
    public void SetIsPlayer(bool value)
    {
        isPlayer = value;
    }
    private void Update()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
            }
        }
    }
    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage * (1f - damageReduction)));
        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamaged?.Invoke();
        GameProgressionManager.Instance?.ShowDamageNumber(transform.position, finalDamage, isPlayer);
        if (invincibilityDuration > 0f)
        {
            isInvincible = true;
            invincibilityTimer = invincibilityDuration;
        }
        if (cachedRenderer != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(DamageFlash());
        }
        if (!isPlayer && rb != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Vector2 knockDir = ((Vector2)transform.position - (Vector2)player.transform.position).normalized;
                rb.AddForce(knockDir * 4f, ForceMode2D.Impulse);
            }
        }
        if (isPlayer)
        {
            CameraFollow cam = Object.FindFirstObjectByType<CameraFollow>();
            if (cam != null) cam.Shake(0.2f, 0.25f);
            FogOfWarManager.Instance?.OnPlayerDamaged(1f);
        }
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public void FullHeal()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;
        OnDeath?.Invoke();
        if (isPlayer)
        {
            GameManager.Instance?.PlayerDied();
        }
        else
        {
            GameProgressionManager.Instance?.SpawnCoins(transform.position, Random.Range(1, 4));
            GameProgressionManager.Instance?.SpawnImpact(transform.position, originalColor);
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(DeathEffect());
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
    private System.Collections.IEnumerator DamageFlash()
    {
        if (cachedRenderer == null) yield break;
        for (int i = 0; i < 2; i++)
        {
            if (this == null || cachedRenderer == null) yield break;
            cachedRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            if (this == null || cachedRenderer == null) yield break;
            cachedRenderer.color = originalColor;
            yield return new WaitForSeconds(0.08f);
        }
    }
    private System.Collections.IEnumerator DeathEffect()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (cachedRenderer != null)
        {
            float timer = 0f;
            float duration = 0.3f;
            Vector3 originalScale = transform.localScale;
            while (timer < duration)
            {
                if (this == null) yield break;
                timer += Time.deltaTime;
                float t = timer / duration;
                transform.localScale = originalScale * (1f + t * 0.5f);
                Color c = cachedRenderer.color;
                c.a = 1f - t;
                cachedRenderer.color = c;
                yield return null;
            }
        }
        Destroy(gameObject);
    }
    public void IncreaseDamageReduction(float amount)
    {
        damageReduction = Mathf.Clamp01(damageReduction + amount);
    }
}
