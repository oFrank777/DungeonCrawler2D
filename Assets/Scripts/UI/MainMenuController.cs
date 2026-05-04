using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    private Image fadeOverlay;
    private bool isTransitioning = false;
    private float fadeTimer = 0f;
    private const float FADE_DURATION = 0.8f;
    private void Start()
    {
        Time.timeScale = 1f; 
        if (playButton == null) CreateMenuUI();
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
    }
    private void Update()
    {
        if (isTransitioning)
        {
            fadeTimer += Time.deltaTime;
            if (fadeOverlay != null)
            {
                float t = Mathf.Clamp01(fadeTimer / FADE_DURATION);
                fadeOverlay.color = new Color(0f, 0f, 0f, t);
            }
            if (fadeTimer >= FADE_DURATION)
            {
                SceneManager.LoadScene("SampleScene");
            }
        }
    }
    private void CreateMenuUI()
    {
        GameObject cObj = new GameObject("MenuCanvas");
        Canvas canvas = cObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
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
        Transform ct = canvas.transform;
        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(ct, false);
        Image bgI = bg.AddComponent<Image>();
        bgI.color = new Color(0.03f, 0.03f, 0.08f);
        bgI.raycastTarget = false;
        RectTransform bgR = bg.GetComponent<RectTransform>();
        bgR.anchorMin = Vector2.zero;
        bgR.anchorMax = Vector2.one;
        bgR.sizeDelta = Vector2.zero;
        GameObject decor = new GameObject("Decor");
        decor.transform.SetParent(ct, false);
        Image decorImg = decor.AddComponent<Image>();
        decorImg.color = new Color(0.8f, 0.25f, 0.25f, 0.6f);
        decorImg.raycastTarget = false;
        RectTransform decorRt = decor.GetComponent<RectTransform>();
        decorRt.anchorMin = new Vector2(0.2f, 0.86f);
        decorRt.anchorMax = new Vector2(0.8f, 0.865f);
        decorRt.sizeDelta = Vector2.zero;
        GameObject title = new GameObject("Title");
        title.transform.SetParent(ct, false);
        Text tText = title.AddComponent<Text>();
        tText.text = "DUNGEON\nCRAWLER";
        tText.fontSize = 60;
        tText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tText.color = new Color(0.9f, 0.3f, 0.25f);
        tText.alignment = TextAnchor.MiddleCenter;
        tText.fontStyle = FontStyle.Bold;
        RectTransform tR = title.GetComponent<RectTransform>();
        tR.anchorMin = new Vector2(0.15f, 0.6f);
        tR.anchorMax = new Vector2(0.85f, 0.85f);
        tR.sizeDelta = Vector2.zero;
        GameObject sub = new GameObject("Subtitle");
        sub.transform.SetParent(ct, false);
        Text sText = sub.AddComponent<Text>();
        sText.text = "Explora las profundidades";
        sText.fontSize = 20;
        sText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        sText.color = new Color(0.55f, 0.55f, 0.65f);
        sText.alignment = TextAnchor.MiddleCenter;
        sText.fontStyle = FontStyle.Italic;
        RectTransform sR = sub.GetComponent<RectTransform>();
        sR.anchorMin = new Vector2(0.25f, 0.54f);
        sR.anchorMax = new Vector2(0.75f, 0.61f);
        sR.sizeDelta = Vector2.zero;
        playButton = MakeButton(ct, "PlayBtn", "▶  JUGAR",
            new Vector2(0.33f, 0.35f), new Vector2(0.67f, 0.46f),
            new Color(0.18f, 0.6f, 0.28f));
        exitButton = MakeButton(ct, "ExitBtn", "✕  SALIR",
            new Vector2(0.33f, 0.21f), new Vector2(0.67f, 0.32f),
            new Color(0.55f, 0.18f, 0.18f));
        GameObject hint = new GameObject("Hint");
        hint.transform.SetParent(ct, false);
        Text hText = hint.AddComponent<Text>();
        hText.text = "WASD: Mover  |  Mouse: Apuntar  |  Click: Disparar  |  ESC: Pausa";
        hText.fontSize = 14;
        hText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hText.color = new Color(0.4f, 0.4f, 0.45f);
        hText.alignment = TextAnchor.MiddleCenter;
        RectTransform hR = hint.GetComponent<RectTransform>();
        hR.anchorMin = new Vector2(0.1f, 0.05f);
        hR.anchorMax = new Vector2(0.9f, 0.12f);
        hR.sizeDelta = Vector2.zero;
        GameObject ver = new GameObject("Version");
        ver.transform.SetParent(ct, false);
        Text vText = ver.AddComponent<Text>();
        vText.text = "v1.0";
        vText.fontSize = 12;
        vText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        vText.color = new Color(0.3f, 0.3f, 0.35f);
        vText.alignment = TextAnchor.LowerRight;
        RectTransform vR = ver.GetComponent<RectTransform>();
        vR.anchorMin = new Vector2(0.85f, 0.01f);
        vR.anchorMax = new Vector2(0.99f, 0.05f);
        vR.sizeDelta = Vector2.zero;
        GameObject fadeObj = new GameObject("FadeOverlay");
        fadeObj.transform.SetParent(ct, false);
        fadeOverlay = fadeObj.AddComponent<Image>();
        fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
        fadeOverlay.raycastTarget = false;
        RectTransform fadeRt = fadeObj.GetComponent<RectTransform>();
        fadeRt.anchorMin = Vector2.zero;
        fadeRt.anchorMax = Vector2.one;
        fadeRt.sizeDelta = Vector2.zero;
    }
    private Button MakeButton(Transform parent, string name, string text,
        Vector2 amin, Vector2 amax, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = color;
        Button btn = obj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = color;
        cb.highlightedColor = color * 1.35f;
        cb.pressedColor = color * 0.65f;
        cb.selectedColor = color;
        btn.colors = cb;
        RectTransform r = obj.GetComponent<RectTransform>();
        r.anchorMin = amin;
        r.anchorMax = amax;
        r.sizeDelta = Vector2.zero;
        GameObject tObj = new GameObject("Text");
        tObj.transform.SetParent(obj.transform, false);
        Text t = tObj.AddComponent<Text>();
        t.text = text;
        t.fontSize = 26;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        t.fontStyle = FontStyle.Bold;
        RectTransform tr = tObj.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.sizeDelta = Vector2.zero;
        return btn;
    }
    private void OnPlayClicked()
    {
        if (isTransitioning) return;
        isTransitioning = true;
        fadeTimer = 0f;
        if (playButton != null) playButton.interactable = false;
        if (exitButton != null) exitButton.interactable = false;
    }
    private void OnExitClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
