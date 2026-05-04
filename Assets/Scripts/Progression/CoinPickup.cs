using UnityEngine;
public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private float magnetRange = 2.5f;
    [SerializeField] private float magnetSpeed = 8f;
    [SerializeField] private float bobSpeed = 4f;
    [SerializeField] private float bobAmount = 0.1f;
    [SerializeField] private float rotationSpeed = 120f;
    private Transform player;
    private Vector3 basePos;
    private bool collected = false;
    private float spawnTime;
    private SpriteRenderer sr;
    private void OnEnable()
    {
        collected = false;
        spawnTime = Time.time;
        basePos = transform.position;
        player = null;
        sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCoinSprite();
            sr.color = new Color(1f, 0.85f, 0.2f);
            sr.sortingOrder = 110;
        }
        transform.localScale = Vector3.zero;
    }
    private void Update()
    {
        if (collected) return;
        float elapsed = Time.time - spawnTime;
        if (elapsed < 0.3f)
        {
            float t = elapsed / 0.3f;
            float scale = t * t * (3f - 2f * t); 
            transform.localScale = Vector3.one * 0.4f * scale;
            return;
        }
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return;
        }
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        float brightness = 0.85f + Mathf.Sin(Time.time * 3f) * 0.15f;
        sr.color = new Color(brightness, brightness * 0.85f, 0.2f);
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist < magnetRange)
        {
            float speed = magnetSpeed * (1f + (magnetRange - dist) / magnetRange * 3f);
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
            if (dist < 0.4f)
            {
                Collect();
            }
        }
        else
        {
            transform.position = basePos + Vector3.up * bob;
        }
    }
    private void Collect()
    {
        collected = true;
        GameProgressionManager.Instance?.AddCoins(coinValue);
        gameObject.SetActive(false);
    }
    public void SetValue(int value)
    {
        coinValue = value;
    }
    private Sprite CreateCoinSprite()
    {
        int size = 12;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                if (dist <= radius)
                {
                    float edge = Mathf.Clamp01((radius - dist) / 1.2f);
                    float highlight = Mathf.Clamp01(1f - dist / radius * 0.4f);
                    tex.SetPixel(x, y, new Color(highlight, highlight, highlight, edge));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
