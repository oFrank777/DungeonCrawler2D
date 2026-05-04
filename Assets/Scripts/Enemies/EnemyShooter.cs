using UnityEngine;
public class EnemyShooter : MonoBehaviour
{
    [Header("Movimiento (TRASLACIÓN)")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float preferredDistance = 5f;
    [SerializeField] private float retreatThreshold = 3f;
    [SerializeField] private float smoothAcceleration = 8f;
    [Header("Disparo")]
    [SerializeField] private GameObject enemyProjectilePrefab;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private int projectileDamage = 8;
    [Header("Rotación")]
    [SerializeField] private float rotationSpeed = 6f;
    private Transform player;
    private Rigidbody2D rb;
    private float fireTimer = 0f;
    private float playerSearchTimer = 0f;
    private bool hasCreatedProjectilePrefab = false;
    private enum State { Idle, MaintainDistance }
    private State currentState = State.Idle;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
        FindPlayer();
        EnsureProjectilePrefab();
    }
    private void EnsureProjectilePrefab()
    {
        if (enemyProjectilePrefab != null || hasCreatedProjectilePrefab) return;
        enemyProjectilePrefab = new GameObject("EnemyProjectilePrefab");
        enemyProjectilePrefab.SetActive(false);
        SpriteRenderer sr = enemyProjectilePrefab.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(16);
        sr.color = new Color(1f, 0.3f, 0.2f);
        sr.sortingOrder = 105; 
        enemyProjectilePrefab.transform.localScale = Vector3.one * 0.3f;
        CircleCollider2D col = enemyProjectilePrefab.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;
        Rigidbody2D projRb = enemyProjectilePrefab.AddComponent<Rigidbody2D>();
        projRb.gravityScale = 0f;
        enemyProjectilePrefab.AddComponent<EnemyProjectile>();
        hasCreatedProjectilePrefab = true;
    }
    private Sprite CreateCircleSprite(int resolution)
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Vector2 center = new Vector2(resolution / 2f, resolution / 2f);
        float radius = resolution / 2f;
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                if (dist <= radius)
                {
                    float edge = Mathf.Clamp01((radius - dist) / 1.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, edge));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
    }
    private void Update()
    {
        if (player == null)
        {
            playerSearchTimer -= Time.deltaTime;
            if (playerSearchTimer <= 0f)
            {
                FindPlayer();
                playerSearchTimer = 1f;
            }
            return;
        }
        fireTimer -= Time.deltaTime;
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        if (distToPlayer <= detectionRange)
        {
            currentState = State.MaintainDistance;
            RotateTowardsPlayer();
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
        else
        {
            currentState = State.Idle;
        }
    }
    private void FixedUpdate()
    {
        if (player == null) return;
        switch (currentState)
        {
            case State.Idle:
                rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, 5f * Time.fixedDeltaTime);
                break;
            case State.MaintainDistance:
                MaintainDistance();
                break;
        }
    }
    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }
    private void RotateTowardsPlayer()
    {
        Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
        if (dir.sqrMagnitude < 0.001f) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    private void MaintainDistance()
    {
        float dist = Vector2.Distance(transform.position, player.position);
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        Vector2 targetVelocity;
        if (dist < retreatThreshold)
        {
            targetVelocity = -direction * moveSpeed;
        }
        else if (dist > preferredDistance + 1f)
        {
            targetVelocity = direction * moveSpeed * 0.5f;
        }
        else
        {
            targetVelocity = Vector2.zero;
        }
        rb.velocity = Vector2.Lerp(rb.velocity, targetVelocity, smoothAcceleration * Time.fixedDeltaTime);
    }
    private void Shoot()
    {
        if (enemyProjectilePrefab == null || player == null) return;
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject proj = Instantiate(
            enemyProjectilePrefab,
            transform.position,
            Quaternion.Euler(0f, 0f, angle - 90f)
        );
        proj.SetActive(true); 
        EnemyProjectile ep = proj.GetComponent<EnemyProjectile>();
        if (ep != null)
        {
            ep.Initialize(direction, projectileSpeed, projectileDamage);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, preferredDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, retreatThreshold);
    }
}
