using UnityEngine;
public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        ScaleUp,
        SpeedBoost,
        LightBoost,
        Heal
    }
    [Header("Configuración")]
    [SerializeField] private PowerUpType type = PowerUpType.SpeedBoost;
    [Header("Valores de mejora")]
    [SerializeField] private float scaleIncrease = 0.2f;
    [SerializeField] private float speedMultiplierBoost = 0.3f;
    [SerializeField] private float lightRadiusBoost = 1f;
    [SerializeField] private int healAmount = 25;
    [Header("Visual")]
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private float bobAmount = 0.15f;
    [SerializeField] private float rotationSpeed = 90f;
    private Vector3 startPos;
    private bool hasStartPos = false;
    private void Start()
    {
        startPos = transform.position;
        hasStartPos = true;
    }
    private void Update()
    {
        if (!hasStartPos) return;
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.position = startPos + Vector3.up * yOffset;
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        ApplyPowerUp(other.gameObject);
        Destroy(gameObject);
    }
    private void ApplyPowerUp(GameObject player)
    {
        switch (type)
        {
            case PowerUpType.ScaleUp:
                PlayerController pc = player.GetComponent<PlayerController>();
                if (pc != null)
                {
                    pc.SetScale(pc.GetCurrentScale() + scaleIncrease);
                }
                break;
            case PowerUpType.SpeedBoost:
                PlayerController pcSpeed = player.GetComponent<PlayerController>();
                if (pcSpeed != null)
                {
                    pcSpeed.SpeedMultiplier += speedMultiplierBoost;
                }
                break;
            case PowerUpType.LightBoost:
                if (FogOfWarManager.Instance != null)
                {
                    FogOfWarManager.Instance.IncreaseVisionRadius(lightRadiusBoost);
                }
                break;
            case PowerUpType.Heal:
                HealthSystem hs = player.GetComponent<HealthSystem>();
                if (hs != null)
                {
                    hs.Heal(healAmount);
                }
                break;
        }
    }
    public void SetRandomType()
    {
        int random = Random.Range(0, 4);
        type = (PowerUpType)random;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            switch (type)
            {
                case PowerUpType.ScaleUp:
                    sr.color = new Color(0.8f, 0.4f, 1f); 
                    break;
                case PowerUpType.SpeedBoost:
                    sr.color = new Color(0.2f, 0.8f, 1f); 
                    break;
                case PowerUpType.LightBoost:
                    sr.color = new Color(1f, 1f, 0.3f); 
                    break;
                case PowerUpType.Heal:
                    sr.color = new Color(0.2f, 1f, 0.3f); 
                    break;
            }
        }
    }
}
