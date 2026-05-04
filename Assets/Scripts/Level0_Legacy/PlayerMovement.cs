using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    [Header("Dash / Flash")]
    public float dashForce = 14f;
    public float dashCooldown = 2f;
    private Rigidbody2D rb;
    private Vector2 move;
    private float lastDashTime;
    private bool isDashing = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        GameObject floor = GameObject.Find("Tilemap_Piso");
        if (floor == null) floor = GameObject.Find("Piso");
        if (floor == null) floor = GameObject.Find("Floor");
        if (floor != null)
        {
            Collider2D floorCol = floor.GetComponent<Collider2D>();
            if (floorCol != null) floorCol.enabled = false;
        }
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = false;
        }
    }
    void Start()
    {
        if (!gameObject.CompareTag("Player"))
        {
            gameObject.tag = "Player";
        }
    }
    void Update()
    {
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");
        move = move.normalized;
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > lastDashTime + dashCooldown)
        {
            if (move.magnitude > 0.1f)
            {
                Dash();
            }
        }
    }
    void FixedUpdate()
    {
        if (!isDashing)
        {
            rb.velocity = move * speed;
        }
    }
    void Dash()
    {
        isDashing = true;
        rb.velocity = move * dashForce;
        lastDashTime = Time.time;
        Invoke(nameof(StopDash), 0.15f);
    }
    void StopDash()
    {
        isDashing = false;
    }
}
