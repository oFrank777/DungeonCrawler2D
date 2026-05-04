using UnityEngine;
public class ExitPortal : MonoBehaviour
{
    [Header("Efecto Visual")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseMin = 0.8f;
    [SerializeField] private float pulseMax = 1.3f;
    [SerializeField] private float rotationSpeed = 30f;
    private Vector3 baseScale;
    private void Start()
    {
        baseScale = transform.localScale;
    }
    private void Update()
    {
        float pulse = Mathf.Lerp(pulseMin, pulseMax,
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        transform.localScale = baseScale * pulse;
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.LevelComplete();
        }
    }
}
