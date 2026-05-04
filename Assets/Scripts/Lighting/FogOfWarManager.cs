using UnityEngine;
public class FogOfWarManager : MonoBehaviour
{
    public static FogOfWarManager Instance { get; private set; }
    [Header("Visión")]
    [SerializeField] private float baseVisionRadius = 6f;
    [SerializeField] private float innerRadiusRatio = 0.55f;
    [SerializeField] private int texSize = 128; 
    [Header("Explorado")]
    [SerializeField] private byte exploredAlpha = 140; 
    [Header("Neblina")]
    [SerializeField] private float noiseScale = 10f;
    [SerializeField] private float noiseSpeed = 0.35f;
    [SerializeField] private float noiseStrength = 1.5f;
    private float currentVisionRadius;
    private float visionDamageReduction = 0f;
    private float visionRecoveryTimer = 0f;
    private Texture2D fogTex;
    private Color32[] pixels;
    private byte[] revealMap; 
    private GameObject fogObj;
    private SpriteRenderer fogSR;
    private Transform player;
    private Vector2 worldSize;
    private Vector2 worldOrigin;
    private bool initialized = false;
    private int lastPx = -999, lastPy = -999;
    private float texelsPerUnit;
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }
    public void Initialize(Vector2 center, Vector2 size)
    {
        if (fogObj != null) Destroy(fogObj);
        currentVisionRadius = baseVisionRadius;
        worldSize = size + new Vector2(40f, 40f);
        worldOrigin = center - worldSize / 2f;
        texelsPerUnit = texSize / worldSize.x;
        int totalPixels = texSize * texSize;
        fogTex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        fogTex.filterMode = FilterMode.Bilinear;
        fogTex.wrapMode = TextureWrapMode.Clamp;
        pixels = new Color32[totalPixels];
        revealMap = new byte[totalPixels];
        for (int i = 0; i < totalPixels; i++)
        {
            pixels[i] = new Color32(0, 0, 0, 255);
            revealMap[i] = 255;
        }
        fogTex.SetPixels32(pixels);
        fogTex.Apply();
        float ppu = texSize / worldSize.x;
        fogObj = new GameObject("FogOverlay");
        fogObj.transform.position = new Vector3(center.x, center.y, 0f);
        fogSR = fogObj.AddComponent<SpriteRenderer>();
        fogSR.sprite = Sprite.Create(fogTex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f), ppu);
        fogSR.sortingOrder = 100;
        initialized = true;
        lastPx = -999;
        lastPy = -999;
    }
    private void Update()
    {
        if (!initialized) return;
        if (visionDamageReduction > 0f)
        {
            visionRecoveryTimer -= Time.deltaTime;
            if (visionRecoveryTimer <= 0f)
            {
                visionDamageReduction = Mathf.MoveTowards(visionDamageReduction, 0f, Time.deltaTime * 3f);
            }
        }
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return;
        }
        float effectiveRadius = currentVisionRadius - visionDamageReduction;
        effectiveRadius = Mathf.Max(effectiveRadius, 2f);
        Vector2 wp = (Vector2)player.position - worldOrigin;
        int px = Mathf.RoundToInt(wp.x * texelsPerUnit);
        int py = Mathf.RoundToInt(wp.y * texelsPerUnit);
        if (px == lastPx && py == lastPy) return;
        int rPx = Mathf.RoundToInt(effectiveRadius * texelsPerUnit);
        int iPx = Mathf.RoundToInt(effectiveRadius * innerRadiusRatio * texelsPerUnit);
        if (lastPx > -900) FadeOldArea(lastPx, lastPy, rPx + 3);
        RevealArea(px, py, rPx, iPx);
        fogTex.SetPixels32(pixels);
        fogTex.Apply(false); 
        lastPx = px;
        lastPy = py;
    }
    private void FadeOldArea(int cx, int cy, int r)
    {
        int xMin = Mathf.Max(0, cx - r);
        int xMax = Mathf.Min(texSize - 1, cx + r);
        int yMin = Mathf.Max(0, cy - r);
        int yMax = Mathf.Min(texSize - 1, cy + r);
        for (int y = yMin; y <= yMax; y++)
        {
            int rowStart = y * texSize;
            for (int x = xMin; x <= xMax; x++)
            {
                int i = rowStart + x;
                if (pixels[i].a < exploredAlpha)
                    pixels[i].a = exploredAlpha;
            }
        }
    }
    private void RevealArea(int cx, int cy, int r, int innerR)
    {
        int xMin = Mathf.Max(0, cx - r - 2);
        int xMax = Mathf.Min(texSize - 1, cx + r + 2);
        int yMin = Mathf.Max(0, cy - r - 2);
        int yMax = Mathf.Min(texSize - 1, cy + r + 2);
        float time = Time.time * noiseSpeed;
        float rSq = (r + 2) * (r + 2);
        for (int y = yMin; y <= yMax; y++)
        {
            int rowStart = y * texSize;
            float dy = y - cy;
            float dySq = dy * dy;
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = x - cx;
                float distSq = dx * dx + dySq;
                if (distSq > rSq) continue;
                float dist = Mathf.Sqrt(distSq);
                float noise = Mathf.PerlinNoise(x / noiseScale + time, y / noiseScale + time * 0.7f);
                float dR = r + (noise - 0.5f) * noiseStrength * r * 0.25f;
                float dI = innerR + (noise - 0.5f) * noiseStrength * innerR * 0.1f;
                byte targetAlpha;
                if (dist <= dI)
                {
                    targetAlpha = 0;
                }
                else if (dist <= dR)
                {
                    float t = (dist - dI) / Mathf.Max(0.1f, dR - dI);
                    t = Mathf.Clamp01(t);
                    t = t * t * (3f - 2f * t); 
                    targetAlpha = (byte)(t * exploredAlpha);
                }
                else continue;
                int i = rowStart + x;
                if (pixels[i].a > targetAlpha)
                {
                    pixels[i].a = targetAlpha;
                    if (revealMap[i] > targetAlpha)
                        revealMap[i] = targetAlpha;
                }
            }
        }
    }
    public void OnPlayerDamaged(float amount = 1.5f)
    {
        visionDamageReduction = Mathf.Min(visionDamageReduction + amount, currentVisionRadius * 0.5f);
        visionRecoveryTimer = 0.8f; 
    }
    public void IncreaseVisionRadius(float amount)
    {
        currentVisionRadius += amount;
        lastPx = -999; 
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (fogObj != null) Destroy(fogObj);
    }
}
