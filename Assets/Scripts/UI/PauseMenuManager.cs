using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance { get; private set; }
    private bool isPaused = false;
    private GameObject pausePanel;
    private Canvas pauseCanvas;
    private bool upgradeActive = false;
    public bool IsPaused => isPaused;
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
    private void Start()
    {
        CreatePauseUI();
        if (GameProgressionManager.Instance != null)
        {
            GameProgressionManager.Instance.OnUpgradeSelected += () => upgradeActive = false;
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (upgradeActive) return;
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }
    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }
    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }
    private void Restart()
    {
        Resume(); 
        GameManager.Instance?.RestartGame();
    }
    private void QuitToMenu()
    {
        Resume(); 
        GameManager.Instance?.GoToMainMenu();
    }
    public void SetUpgradeActive(bool active)
    {
        upgradeActive = active;
    }
    private void CreatePauseUI()
    {
        GameObject canvasObj = new GameObject("PauseCanvas");
        canvasObj.transform.SetParent(transform);
        pauseCanvas = canvasObj.AddComponent<Canvas>();
        pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        pauseCanvas.sortingOrder = 250; 
        CanvasScaler cs = canvasObj.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
        Transform ct = canvasObj.transform;
        pausePanel = new GameObject("PausePanel");
        pausePanel.transform.SetParent(ct, false);
        Image panelBg = pausePanel.AddComponent<Image>();
        panelBg.color = new Color(0f, 0f, 0f, 0.8f);
        panelBg.raycastTarget = true;
        RectTransform panelRt = pausePanel.GetComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.sizeDelta = Vector2.zero;
        CreateText(pausePanel.transform, "PauseTitle", "PAUSA",
            new Vector2(0.25f, 0.65f), new Vector2(0.75f, 0.82f),
            new Color(1f, 0.95f, 0.8f), 52, FontStyle.Bold);
        Button resumeBtn = CreateButton(pausePanel.transform, "ResumeBtn", "CONTINUAR",
            new Vector2(0.32f, 0.48f), new Vector2(0.68f, 0.58f),
            new Color(0.2f, 0.65f, 0.3f));
        resumeBtn.onClick.AddListener(Resume);
        Button restartBtn = CreateButton(pausePanel.transform, "RestartBtn", "REINICIAR",
            new Vector2(0.32f, 0.34f), new Vector2(0.68f, 0.44f),
            new Color(0.65f, 0.55f, 0.15f));
        restartBtn.onClick.AddListener(Restart);
        Button quitBtn = CreateButton(pausePanel.transform, "QuitBtn", "MENÚ PRINCIPAL",
            new Vector2(0.32f, 0.20f), new Vector2(0.68f, 0.30f),
            new Color(0.65f, 0.2f, 0.2f));
        quitBtn.onClick.AddListener(QuitToMenu);
        CreateText(pausePanel.transform, "Instructions", "ESC o P para reanudar",
            new Vector2(0.3f, 0.10f), new Vector2(0.7f, 0.17f),
            new Color(0.5f, 0.5f, 0.55f), 16, FontStyle.Italic);
        pausePanel.SetActive(false);
    }
    private Text CreateText(Transform parent, string name, string content,
        Vector2 anchorMin, Vector2 anchorMax, Color color, int fontSize, FontStyle style = FontStyle.Normal)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = style;
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = Vector2.zero;
        return text;
    }
    private Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Color bgColor)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = bgColor;
        Button btn = obj.AddComponent<Button>();
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = Vector2.zero;
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.3f;
        cb.pressedColor = bgColor * 0.7f;
        cb.selectedColor = bgColor;
        btn.colors = cb;
        CreateText(obj.transform, "Label", label,
            Vector2.zero, Vector2.one, Color.white, 22, FontStyle.Bold);
        return btn;
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
