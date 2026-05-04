using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("Estado del juego")]
    [SerializeField] private bool isGameActive = false;
    [Header("Referencias")]
    [SerializeField] private DungeonGenerator dungeonGenerator;
    private GameObject playerInstance;
    private int currentLevel = 1;
    private int maxLevels = 5; 
    private bool isTransitioning = false;
    public System.Action OnGameStarted;
    public System.Action OnGameOver;
    public System.Action OnLevelCompleted;
    public System.Action<int> OnLevelChanged;
    public bool IsGameActive => isGameActive;
    public int CurrentLevel => currentLevel;
    public int MaxLevels => maxLevels;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;
    }
    private void Start()
    {
        StartGame();
    }
    public void StartGame()
    {
        isGameActive = true;
        currentLevel = 1;
        if (dungeonGenerator == null)
        {
            dungeonGenerator = Object.FindFirstObjectByType<DungeonGenerator>();
        }
        if (dungeonGenerator == null)
        {
            GameObject dgObj = new GameObject("DungeonGenerator");
            dungeonGenerator = dgObj.AddComponent<DungeonGenerator>();
        }
        dungeonGenerator.GenerateDungeon();
        if (FogOfWarManager.Instance != null)
        {
            FogOfWarManager.Instance.Initialize(Vector2.zero, new Vector2(200f, 200f));
        }
        SetupPlayer();
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null)
        {
            ui.ShowHUD();
            ui.HideGameOver();
            ui.FadeIn(2f);
        }
        isTransitioning = false;
        OnGameStarted?.Invoke();
        OnLevelChanged?.Invoke(currentLevel);
    }
    private void SetupPlayer()
    {
        playerInstance = GameObject.FindGameObjectWithTag("Player");
        if (playerInstance == null)
        {
            playerInstance = CreatePlayer();
        }
        playerInstance.transform.position = dungeonGenerator.StartPosition;
        CameraFollow camFollow = Object.FindFirstObjectByType<CameraFollow>();
        if (camFollow != null)
        {
            camFollow.SetTarget(playerInstance.transform);
            camFollow.SnapToTarget();
        }
    }
    private GameObject CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = CreateTriangleSprite();
        sr.color = new Color(0.3f, 0.8f, 0.4f);
        sr.sortingOrder = 110; 
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D col = player.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.8f);
        player.AddComponent<PlayerController>();
        HealthSystem hs = player.AddComponent<HealthSystem>();
        hs.SetIsPlayer(true);
        PlayerShooting ps = player.AddComponent<PlayerShooting>();
        GameObject projPrefab = new GameObject("PlayerProjectile");
        projPrefab.SetActive(false);
        SpriteRenderer projSr = projPrefab.AddComponent<SpriteRenderer>();
        projSr.sprite = CreateCircleSprite(16, Color.white);
        projSr.color = new Color(0.4f, 1f, 0.5f);
        projSr.sortingOrder = 105; 
        projPrefab.transform.localScale = Vector3.one * 0.35f;
        CircleCollider2D projCol = projPrefab.AddComponent<CircleCollider2D>();
        projCol.isTrigger = true;
        projCol.radius = 0.4f;
        Rigidbody2D projRb = projPrefab.AddComponent<Rigidbody2D>();
        projRb.gravityScale = 0f;
        projRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        projPrefab.AddComponent<Projectile>();
        ps.SetProjectilePrefab(projPrefab);
        return player;
    }
    private Sprite CreateTriangleSprite()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] clear = new Color[size * size];
        for (int i = 0; i < clear.Length; i++) clear[i] = Color.clear;
        tex.SetPixels(clear);
        for (int y = 0; y < size; y++)
        {
            float progress = 1f - ((float)y / size);
            int width = Mathf.Max(1, (int)(progress * size * 0.75f));
            int startX = (size - width) / 2;
            for (int x = startX; x < startX + width; x++)
            {
                if (x >= 0 && x < size)
                {
                    tex.SetPixel(x, y, Color.white);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    private Sprite CreateCircleSprite(int resolution, Color color)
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
                    tex.SetPixel(x, y, new Color(color.r, color.g, color.b, edge));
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
    public void PlayerDied()
    {
        isGameActive = false;
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null)
        {
            ui.ShowGameOver();
        }
        OnGameOver?.Invoke();
    }
    public void LevelComplete()
    {
        if (isTransitioning) return;
        if (currentLevel >= maxLevels)
        {
            Victory();
            return;
        }
        isTransitioning = true;
        currentLevel++;
        OnLevelCompleted?.Invoke();
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null) ui.FadeOut(4f);
        StartCoroutine(TransitionToNextLevel());
    }
    private System.Collections.IEnumerator TransitionToNextLevel()
    {
        yield return new WaitForSeconds(0.6f);
        dungeonGenerator.GenerateDungeon();
        if (FogOfWarManager.Instance != null)
            FogOfWarManager.Instance.Initialize(Vector2.zero, new Vector2(200f, 200f));
        if (playerInstance != null)
        {
            playerInstance.transform.position = dungeonGenerator.StartPosition;
            HealthSystem hs = playerInstance.GetComponent<HealthSystem>();
            if (hs != null) hs.Heal(30);
        }
        CameraFollow camFollow = Object.FindFirstObjectByType<CameraFollow>();
        if (camFollow != null) camFollow.SnapToTarget();
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null) ui.FadeIn(2f);
        isTransitioning = false;
        OnLevelChanged?.Invoke(currentLevel);
    }
    private void Victory()
    {
        isGameActive = false;
        UIManager ui = Object.FindFirstObjectByType<UIManager>();
        if (ui != null) ui.ShowVictory(currentLevel);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GoToMainMenu()
    {
        Instance = null;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
