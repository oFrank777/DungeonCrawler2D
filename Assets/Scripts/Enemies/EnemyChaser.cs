using UnityEngine;
public class EnemyChaser : MonoBehaviour
{
    [Header("Movimiento (TRASLACIÓN)")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float smoothAcceleration = 15f;
    [Header("Ataque")]
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private int attackDamage = 10;
    [Header("Escalado de Ataque (ESCALADO)")]
    [SerializeField] private float attackScaleMultiplier = 1.3f;
    [SerializeField] private float scaleAnimDuration = 0.2f;
    [Header("Rotación")]
    [SerializeField] private float rotationSpeed = 8f;
    private Transform player;
    private Rigidbody2D rb;
    private float attackTimer = 0f;
    private bool isAttacking = false;
    private Vector3 originalScale;
    private float playerSearchTimer = 0f;
    private enum State { Idle, Chase, Attack }
    private State currentState = State.Idle;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }
    private void Start()
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
        FindPlayer();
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
        attackTimer -= Time.deltaTime;
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        if (distToPlayer <= attackRange)
        {
            currentState = State.Attack;
        }
        else if (distToPlayer <= detectionRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Idle;
        }
        if (currentState != State.Idle)
        {
            RotateTowardsPlayer();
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
            case State.Chase:
                ChasePlayer();
                break;
            case State.Attack:
                rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, 8f * Time.fixedDeltaTime);
                TryAttack();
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
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        if (direction.sqrMagnitude < 0.001f) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    private void ChasePlayer()
    {
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        Vector2 targetVelocity = direction * moveSpeed;
        rb.velocity = Vector2.Lerp(rb.velocity, targetVelocity, smoothAcceleration * Time.fixedDeltaTime);
    }
    private void TryAttack()
    {
        if (attackTimer > 0f || isAttacking) return;
        attackTimer = attackCooldown;
        StartCoroutine(AttackCoroutine());
    }
    private System.Collections.IEnumerator AttackCoroutine()
    {
        isAttacking = true;
        float timer = 0f;
        while (timer < scaleAnimDuration)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / scaleAnimDuration;
            float scale = Mathf.Lerp(1f, attackScaleMultiplier, t);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        if (player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist <= attackRange * 1.5f)
            {
                HealthSystem playerHealth = player.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                }
            }
        }
        timer = 0f;
        while (timer < scaleAnimDuration)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / scaleAnimDuration;
            float scale = Mathf.Lerp(attackScaleMultiplier, 1f, t);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        transform.localScale = originalScale;
        isAttacking = false;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
