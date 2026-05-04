using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Text healthText;
    [SerializeField] private Text levelText;
    [SerializeField] private Text coinText;
    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [Header("Fade")]
    private Image fadeImage;
    private float fadeTarget = 0f;
    private float fadeSpeed = 2f;
    private float displayedHealth = 1f;
    private float targetHealth = 1f;
    private HealthSystem playerHealth;
    private bool isInitialized = false;
    private float playerSearchTimer = 0f;
    private const float PLAYER_SEARCH_INTERVAL = 0.5f;
    private void Start()
    {
        if (hudPanel == null) CreateUI();
        SubscribeToEvents();
        ShowHUD();
        HideGameOver();
        if (fadeImage != null)
        {
            fadeImage.color = Color.black;
            fadeTarget = 0f;
        }
    }
    private void Update()
    {
        if (playerHealth == null && !isInitialized)
        {
            playerSearchTimer -= Time.unscaledDeltaTime;
            if (playerSearchTimer <= 0f)
            {
                playerSearchTimer = PLAYER_SEARCH_INTERVAL;
                TryFindPlayer();
            }
        }
        if (healthBar != null)
        {
            displayedHealth = Mathf.Lerp(displayedHealth, targetHealth, 8f * Time.unscaledDeltaTime);
            healthBar.value = displayedHealth;
            Image fill = healthBar.fillRect?.GetComponent<Image>();
            if (fill != null)
            {
                if (displayedHealth > 0.6f)
                    fill.color = Color.Lerp(new Color(0.9f, 0.6f, 0.1f), new Color(0.2f, 0.85f, 0.3f), (displayedHealth - 0.6f) / 0.4f);
                else if (displayedHealth > 0.3f)
                    fill.color = Color.Lerp(new Color(0.9f, 0.2f, 0.15f), new Color(0.9f, 0.6f, 0.1f), (displayedHealth - 0.3f) / 0.3f);
                else
                    fill.color = new Color(0.9f, 0.15f, 0.1f);
            }
        }
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = Mathf.Lerp(c.a, fadeTarget, fadeSpeed * Time.unscaledDeltaTime);
            fadeImage.color = c;
            fadeImage.raycastTarget = c.a > 0.01f;
        }
    }
    private void TryFindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null && playerHealth.OnHealthChanged != null)
            {
                playerHealth.OnHealthChanged.AddListener(UpdateHealthUI);
                UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
                isInitialized = true;
            }
        }
    }
    private void CreateUI()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject cObj = new GameObject("Canvas");
            canvas = cObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            CanvasScaler cs = cObj.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cObj.AddComponent<GraphicRaycaster>();
            if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }
        Transform ct = canvas.transform;
        GameObject fadeObj = new GameObject("FadeOverlay");
        fadeObj.transform.SetParent(ct, false);
        fadeImage = fadeObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
        RectTransform fadeRT = fadeObj.GetComponent<RectTransform>();
        fadeRT.anchorMin = Vector2.zero;
        fadeRT.anchorMax = Vector2.one;
        fadeRT.sizeDelta = Vector2.zero;
        hudPanel = MakePanel(ct, "HUD", new Color(0, 0, 0, 0));
        RectTransform hr = hudPanel.GetComponent<RectTransform>();
        hr.anchorMin = new Vector2(0, 1);
        hr.anchorMax = new Vector2(0.35f, 1);
        hr.pivot = new Vector2(0, 1);
        hr.offsetMin = new Vector2(15, -80);
        hr.offsetMax = new Vector2(-5, -10);
        GameObject hpBg = new GameObject("HPBackground");
        hpBg.transform.SetParent(hudPanel.transform, false);
        Image hpBgImg = hpBg.AddComponent<Image>();
        hpBgImg.color = new Color(0.15f, 0.08f, 0.08f, 0.9f);
        hpBgImg.raycastTarget = false;
        RectTransform hpBgRt = hpBg.GetComponent<RectTransform>();
        hpBgRt.anchorMin = new Vector2(0, 0.55f);
        hpBgRt.anchorMax = new Vector2(1, 1);
        hpBgRt.offsetMin = new Vector2(5, 2);
        hpBgRt.offsetMax = new Vector2(-5, -5);
        Outline hpOutline = hpBg.AddComponent<Outline>();
        hpOutline.effectColor = new Color(0.5f, 0.2f, 0.2f, 0.6f);
        hpOutline.effectDistance = new Vector2(1, 1);
        GameObject sObj = new GameObject("HealthSlider");
        sObj.transform.SetParent(hpBg.transform, false);
        healthBar = sObj.AddComponent<Slider>();
        RectTransform sr = sObj.GetComponent<RectTransform>();
        sr.anchorMin = Vector2.zero;
        sr.anchorMax = Vector2.one;
        sr.offsetMin = new Vector2(3, 3);
        sr.offsetMax = new Vector2(-3, -3);
        GameObject fa = new GameObject("FillArea");
        fa.transform.SetParent(sObj.transform, false);
        RectTransform faR = fa.AddComponent<RectTransform>();
        faR.anchorMin = Vector2.zero;
        faR.anchorMax = Vector2.one;
        faR.offsetMin = Vector2.zero;
        faR.offsetMax = Vector2.zero;
        GameObject fl = new GameObject("Fill");
        fl.transform.SetParent(fa.transform, false);
        Image fI = fl.AddComponent<Image>();
        fI.color = new Color(0.2f, 0.85f, 0.3f);
        RectTransform fR = fl.GetComponent<RectTransform>();
        fR.anchorMin = Vector2.zero;
        fR.anchorMax = Vector2.one;
        fR.offsetMin = Vector2.zero;
        fR.offsetMax = Vector2.zero;
        healthBar.fillRect = fR;
        healthBar.minValue = 0;
        healthBar.maxValue = 1;
        healthBar.value = 1;
        healthBar.interactable = false;
        GameObject htObj = new GameObject("HPText");
        htObj.transform.SetParent(hudPanel.transform, false);
        healthText = htObj.AddComponent<Text>();
        healthText.text = "HP: 100/100";
        healthText.fontSize = 16;
        healthText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        healthText.color = Color.white;
        healthText.alignment = TextAnchor.MiddleLeft;
        RectTransform htR = htObj.GetComponent<RectTransform>();
        htR.anchorMin = new Vector2(0, 0.25f);
        htR.anchorMax = new Vector2(0.6f, 0.55f);
        htR.offsetMin = new Vector2(8, 0);
        htR.offsetMax = new Vector2(-5, 0);
        GameObject coinObj = new GameObject("CoinText");
        coinObj.transform.SetParent(hudPanel.transform, false);
        coinText = coinObj.AddComponent<Text>();
        coinText.text = "🪙 0";
        coinText.fontSize = 18;
        coinText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        coinText.color = new Color(1f, 0.85f, 0.2f);
        coinText.alignment = TextAnchor.MiddleLeft;
        RectTransform coinR = coinObj.GetComponent<RectTransform>();
        coinR.anchorMin = new Vector2(0, 0);
        coinR.anchorMax = new Vector2(0.5f, 0.25f);
        coinR.offsetMin = new Vector2(8, 0);
        coinR.offsetMax = new Vector2(-5, 0);
        GameObject lvObj = new GameObject("LevelText");
        lvObj.transform.SetParent(ct, false);
        levelText = lvObj.AddComponent<Text>();
        levelText.text = "Nivel 1";
        levelText.fontSize = 22;
        levelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        levelText.color = new Color(0.7f, 0.85f, 1f);
        levelText.alignment = TextAnchor.UpperRight;
        RectTransform lvR = lvObj.GetComponent<RectTransform>();
        lvR.anchorMin = new Vector2(0.7f, 0.95f);
        lvR.anchorMax = Vector2.one;
        lvR.offsetMin = Vector2.zero;
        lvR.offsetMax = new Vector2(-15, -5);
        gameOverPanel = MakePanel(ct, "GameOverPanel", new Color(0, 0, 0, 0.85f));
        RectTransform goR = gameOverPanel.GetComponent<RectTransform>();
        goR.anchorMin = Vector2.zero;
        goR.anchorMax = Vector2.one;
        goR.offsetMin = Vector2.zero;
        goR.offsetMax = Vector2.zero;
        GameObject goT = new GameObject("GOText");
        goT.transform.SetParent(gameOverPanel.transform, false);
        Text got = goT.AddComponent<Text>();
        got.text = "GAME OVER";
        got.fontSize = 52;
        got.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        got.color = new Color(0.9f, 0.2f, 0.2f);
        got.alignment = TextAnchor.MiddleCenter;
        RectTransform gotR = goT.GetComponent<RectTransform>();
        gotR.anchorMin = new Vector2(0.2f, 0.55f);
        gotR.anchorMax = new Vector2(0.8f, 0.75f);
        gotR.offsetMin = Vector2.zero;
        gotR.offsetMax = Vector2.zero;
        restartButton = MakeBtn(gameOverPanel.transform, "Restart", "REINICIAR",
            new Vector2(0.25f, 0.3f), new Vector2(0.48f, 0.42f), new Color(0.2f, 0.7f, 0.3f));
        mainMenuButton = MakeBtn(gameOverPanel.transform, "Menu", "MENÚ",
            new Vector2(0.52f, 0.3f), new Vector2(0.75f, 0.42f), new Color(0.3f, 0.3f, 0.8f));
        gameOverPanel.SetActive(false);
    }
    private GameObject MakePanel(Transform p, string n, Color c)
    {
        GameObject o = new GameObject(n);
        o.transform.SetParent(p, false);
        Image i = o.AddComponent<Image>();
        i.color = c;
        i.raycastTarget = false;
        return o;
    }
    private Button MakeBtn(Transform p, string n, string t, Vector2 amin, Vector2 amax, Color c)
    {
        GameObject o = new GameObject(n);
        o.transform.SetParent(p, false);
        Image i = o.AddComponent<Image>();
        i.color = c;
        Button b = o.AddComponent<Button>();
        RectTransform r = o.GetComponent<RectTransform>();
        r.anchorMin = amin;
        r.anchorMax = amax;
        r.offsetMin = new Vector2(5, 3);
        r.offsetMax = new Vector2(-5, -3);
        GameObject tObj = new GameObject("Txt");
        tObj.transform.SetParent(o.transform, false);
        Text tx = tObj.AddComponent<Text>();
        tx.text = t;
        tx.fontSize = 18;
        tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tx.color = Color.white;
        tx.alignment = TextAnchor.MiddleCenter;
        RectTransform tr = tObj.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;
        return b;
    }
    private void SubscribeToEvents()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartGame());
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(() => GameManager.Instance?.GoToMainMenu());
        if (GameManager.Instance != null)
            GameManager.Instance.OnLevelChanged += UpdateLevelText;
        if (GameProgressionManager.Instance != null)
            GameProgressionManager.Instance.OnCoinsChanged += UpdateCoinUI;
    }
    public void UpdateHealthUI(int current, int max)
    {
        targetHealth = max > 0 ? (float)current / max : 0f;
        if (healthText != null) healthText.text = $"HP: {current}/{max}";
    }
    private void UpdateCoinUI(int total)
    {
        if (coinText != null) coinText.text = $"Coins: {total}";
    }
    private void UpdateLevelText(int level)
    {
        if (levelText != null)
        {
            int max = GameManager.Instance != null ? GameManager.Instance.MaxLevels : 5;
            levelText.text = $"Nivel {level}/{max}";
        }
    }
    public void ShowHUD()
    {
        if (hudPanel != null) hudPanel.SetActive(true);
    }
    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void HideGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void FadeOut(float speed = 3f)
    {
        fadeTarget = 1f;
        fadeSpeed = speed;
    }
    public void FadeIn(float speed = 2f)
    {
        fadeTarget = 0f;
        fadeSpeed = speed;
    }
    public void ResetPlayerReference()
    {
        playerHealth = null;
        isInitialized = false;
        playerSearchTimer = 0f;
    }
    public void ShowVictory(int levelsCompleted)
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        GameObject victoryPanel = new GameObject("VictoryPanel");
        victoryPanel.transform.SetParent(canvas.transform, false);
        Image vpBg = victoryPanel.AddComponent<Image>();
        vpBg.color = new Color(0f, 0f, 0f, 0.9f);
        vpBg.raycastTarget = true;
        RectTransform vpRt = victoryPanel.GetComponent<RectTransform>();
        vpRt.anchorMin = Vector2.zero;
        vpRt.anchorMax = Vector2.one;
        vpRt.sizeDelta = Vector2.zero;
        GameObject titleObj = new GameObject("VictoryTitle");
        titleObj.transform.SetParent(victoryPanel.transform, false);
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "¡VICTORIA!";
        titleText.fontSize = 56;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.color = new Color(1f, 0.85f, 0.2f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
        RectTransform tRt = titleObj.GetComponent<RectTransform>();
        tRt.anchorMin = new Vector2(0.2f, 0.6f);
        tRt.anchorMax = new Vector2(0.8f, 0.78f);
        tRt.sizeDelta = Vector2.zero;
        GameObject subObj = new GameObject("VictorySub");
        subObj.transform.SetParent(victoryPanel.transform, false);
        Text subText = subObj.AddComponent<Text>();
        subText.text = $"Has completado {levelsCompleted} niveles\nLas profundidades han sido conquistadas";
        subText.fontSize = 20;
        subText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        subText.color = new Color(0.8f, 0.8f, 0.85f);
        subText.alignment = TextAnchor.MiddleCenter;
        RectTransform sRt = subObj.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0.2f, 0.48f);
        sRt.anchorMax = new Vector2(0.8f, 0.6f);
        sRt.sizeDelta = Vector2.zero;
        int coins = GameProgressionManager.Instance != null ? GameProgressionManager.Instance.Coins : 0;
        GameObject coinsObj = new GameObject("VictoryCoins");
        coinsObj.transform.SetParent(victoryPanel.transform, false);
        Text coinsText = coinsObj.AddComponent<Text>();
        coinsText.text = $"Monedas recolectadas: {coins}";
        coinsText.fontSize = 18;
        coinsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        coinsText.color = new Color(1f, 0.85f, 0.3f);
        coinsText.alignment = TextAnchor.MiddleCenter;
        RectTransform cRt = coinsObj.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.3f, 0.40f);
        cRt.anchorMax = new Vector2(0.7f, 0.48f);
        cRt.sizeDelta = Vector2.zero;
        Button restartBtn = MakeBtn(victoryPanel.transform, "VRestart", "JUGAR DE NUEVO",
            new Vector2(0.25f, 0.22f), new Vector2(0.48f, 0.34f), new Color(0.2f, 0.65f, 0.3f));
        restartBtn.onClick.AddListener(() => {
            Destroy(victoryPanel);
            Time.timeScale = 1f;
            GameManager.Instance?.RestartGame();
        });
        Button menuBtn = MakeBtn(victoryPanel.transform, "VMenu", "MENÚ PRINCIPAL",
            new Vector2(0.52f, 0.22f), new Vector2(0.75f, 0.34f), new Color(0.3f, 0.3f, 0.8f));
        menuBtn.onClick.AddListener(() => {
            Destroy(victoryPanel);
            Time.timeScale = 1f;
            GameManager.Instance?.GoToMainMenu();
        });
        Time.timeScale = 0f;
    }
    private void UpdateLevelDisplay()
    {
        if (levelText != null && GameManager.Instance != null)
        {
            levelText.text = $"Nivel {GameManager.Instance.CurrentLevel}/{GameManager.Instance.MaxLevels}";
        }
    }
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnLevelChanged -= UpdateLevelText;
        if (GameProgressionManager.Instance != null)
            GameProgressionManager.Instance.OnCoinsChanged -= UpdateCoinUI;
    }
}
