using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float lifetime = 4f;
    private int damage;
    private bool initialized = false;
    private Rigidbody2D rb;
    private float timer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
    }
    private void OnEnable()
    {
        timer = lifetime;
        initialized = false;
    }
    public void Initialize(Vector3 dir, float speed, int dmg)
    {
        damage = dmg;
        initialized = true;
        timer = lifetime;
        Vector2 direction = dir.normalized;
        rb.velocity = direction * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
    private void Update()
    {
        if (!initialized) return;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            DestroyProjectile();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized) return;
        if (other.CompareTag("Player"))
        {
            HealthSystem playerHealth = other.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            GameProgressionManager.Instance?.SpawnImpact(
                transform.position, new Color(1f, 0.3f, 0.2f));
            DestroyProjectile();
        }
        else if (other.CompareTag("Wall"))
        {
            GameProgressionManager.Instance?.SpawnImpact(
                transform.position, new Color(0.6f, 0.5f, 0.3f));
            DestroyProjectile();
        }
    }
    private void DestroyProjectile()
    {
        rb.velocity = Vector2.zero;
        gameObject.SetActive(false);
        if (ObjectPool.Instance == null)
            Destroy(gameObject);
    }
}
