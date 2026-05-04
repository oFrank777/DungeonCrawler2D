using UnityEngine;
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento (TRASLACIÓN)")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 30f;
    [Header("Escalado Base")]
    [SerializeField] private float baseScale = 1f;
    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector2 moveInput;
    private Vector2 currentVelocity;
    private float currentSpeedMultiplier = 1f;
    public float SpeedMultiplier
    {
        get => currentSpeedMultiplier;
        set => currentSpeedMultiplier = Mathf.Clamp(value, 0.5f, 3f);
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }
    private void Start()
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        transform.localScale = Vector3.one * baseScale;
    }
    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(horizontal, vertical).normalized;
        RotateTowardsMouse();
    }
    private void FixedUpdate()
    {
        Vector2 targetVelocity = moveInput * (moveSpeed * currentSpeedMultiplier);
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        rb.velocity = currentVelocity;
    }
    private void RotateTowardsMouse()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector3 direction = mouseWorldPos - transform.position;
        if (direction.sqrMagnitude < 0.01f) return; 
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 12f * Time.deltaTime);
    }
    public void SetScale(float newScale)
    {
        baseScale = Mathf.Clamp(newScale, 0.5f, 2.5f);
        transform.localScale = Vector3.one * baseScale;
    }
    public float GetCurrentScale()
    {
        return baseScale;
    }
}
