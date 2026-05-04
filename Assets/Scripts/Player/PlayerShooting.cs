using UnityEngine;
public class PlayerShooting : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private int projectileDamage = 20;
    [Header("Punto de disparo")]
    [SerializeField] private Transform firePoint;
    [Header("Feedback Visual")]
    [SerializeField] private float recoilScale = 0.85f;
    [SerializeField] private float recoilRecoverySpeed = 10f;
    private Camera mainCamera;
    private float fireTimer = 0f;
    private Vector3 originalScale;
    private bool hasRecoil = false;
    public void SetProjectilePrefab(GameObject prefab)
    {
        projectilePrefab = prefab;
    }
    private void Awake()
    {
        mainCamera = Camera.main;
    }
    private void Start()
    {
        originalScale = transform.localScale;
        if (firePoint == null)
        {
            GameObject fp = new GameObject("FirePoint");
            fp.transform.SetParent(transform);
            fp.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            firePoint = fp.transform;
        }
    }
    private void Update()
    {
        fireTimer -= Time.deltaTime;
        if (Input.GetMouseButton(0) && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireRate;
        }
        if (hasRecoil)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, recoilRecoverySpeed * Time.deltaTime);
            if (Vector3.Distance(transform.localScale, originalScale) < 0.01f)
            {
                transform.localScale = originalScale;
                hasRecoil = false;
            }
        }
    }
    private void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("PlayerShooting: No hay prefab de proyectil asignado.");
            return;
        }
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        Vector3 direction = (mouseWorldPos - firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.Euler(0f, 0f, angle - 90f)
        );
        projectile.SetActive(true); 
        Projectile projScript = projectile.GetComponent<Projectile>();
        if (projScript != null)
        {
            projScript.Initialize(direction, projectileSpeed, projectileDamage);
        }
        ApplyRecoil();
    }
    private void ApplyRecoil()
    {
        originalScale = Vector3.one * GetComponent<PlayerController>()?.GetCurrentScale() ?? Vector3.one;
        transform.localScale = new Vector3(
            originalScale.x * recoilScale,
            originalScale.y * (2f - recoilScale), 
            originalScale.z
        );
        hasRecoil = true;
        CameraFollow cam = Object.FindFirstObjectByType<CameraFollow>();
        if (cam != null) cam.Shake(0.04f, 0.08f);
    }
    public void IncreaseDamage(int amount)
    {
        projectileDamage += amount;
    }
    public void IncreaseFireRate(float reduction)
    {
        fireRate = Mathf.Max(0.08f, fireRate - reduction);
    }
}
