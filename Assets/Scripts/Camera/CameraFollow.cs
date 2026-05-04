using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    [Header("Seguimiento")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [Header("Look-Ahead")]
    [SerializeField] private float lookAheadAmount = 1.5f;
    [SerializeField] private float lookAheadSmooth = 0.15f;
    [Header("Cámara")]
    [SerializeField] private float baseSize = 7f;
    private float shakeDuration;
    private float shakeMaxDuration;
    private float shakeIntensity;
    private Vector3 shakeOffset;
    private Vector3 lookAheadOffset;
    private Vector3 lookAheadVelocity;
    private Camera cam;
    private Vector3 velocity = Vector3.zero;
    private void Awake()
    {
        cam = GetComponent<Camera>();
    }
    private void Start()
    {
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = baseSize;
            cam.backgroundColor = new Color(0.02f, 0.02f, 0.05f);
        }
        if (target == null) FindPlayer();
    }
    private void LateUpdate()
    {
        if (target == null)
        {
            FindPlayer();
            if (target == null) return;
        }
        Vector3 targetLookAhead = Vector3.zero;
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            Vector3 aimDir = (mouseWorld - target.position).normalized;
            targetLookAhead = aimDir * lookAheadAmount;
        }
        lookAheadOffset = Vector3.SmoothDamp(lookAheadOffset, targetLookAhead, ref lookAheadVelocity, lookAheadSmooth);
        Vector3 desiredPos = target.position + offset + lookAheadOffset;
        Vector3 smoothedPos = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
        UpdateShake();
        transform.position = smoothedPos + shakeOffset;
    }
    private void UpdateShake()
    {
        if (shakeDuration > 0f)
        {
            shakeDuration -= Time.unscaledDeltaTime;
            float decay = Mathf.Clamp01(shakeDuration / shakeMaxDuration);
            float x = (Mathf.PerlinNoise(Time.unscaledTime * 25f, 0f) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(0f, Time.unscaledTime * 25f) - 0.5f) * 2f;
            shakeOffset = new Vector3(x, y, 0f) * shakeIntensity * decay;
        }
        else
        {
            shakeOffset = Vector3.Lerp(shakeOffset, Vector3.zero, 15f * Time.unscaledDeltaTime);
        }
    }
    public void Shake(float intensity = 0.15f, float duration = 0.2f)
    {
        if (intensity >= shakeIntensity || shakeDuration <= 0f)
        {
            shakeIntensity = intensity;
            shakeDuration = duration;
            shakeMaxDuration = duration;
        }
    }
    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }
    public void SetTarget(Transform newTarget) { target = newTarget; }
    public void SnapToTarget()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            velocity = Vector3.zero;
            lookAheadOffset = Vector3.zero;
        }
    }
}
