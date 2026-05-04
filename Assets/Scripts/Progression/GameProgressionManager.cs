using UnityEngine;
using System.Collections.Generic;
public class GameProgressionManager : MonoBehaviour
{
    public static GameProgressionManager Instance { get; private set; }
    [Header("Monedas")]
    [SerializeField] private int coins = 0;
    [Header("Prefabs")]
    private GameObject coinPrefab;
    private GameObject damageNumberPrefab;
    private GameObject impactPrefab;
    private bool upgradeActive = false;
    private List<UpgradeOption> currentOptions = new List<UpgradeOption>();
    private GameObject upgradePanel;
    private GameObject[] optionButtons = new GameObject[3];
    public int Coins => coins;
    public System.Action<int> OnCoinsChanged;
    public System.Action OnUpgradeSelected;
    public struct UpgradeOption
    {
        public string name;
        public string description;
        public System.Action apply;
        public Color color;
    }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
    private void Start()
    {
        CreatePrefabs();
    }
    private void CreatePrefabs()
    {
        coinPrefab = new GameObject("CoinPrefab");
        coinPrefab.SetActive(false);
        coinPrefab.AddComponent<CoinPickup>();
        coinPrefab.AddComponent<CircleCollider2D>().isTrigger = true;
        coinPrefab.transform.SetParent(transform);
        damageNumberPrefab = new GameObject("DmgNumPrefab");
        damageNumberPrefab.SetActive(false);
        damageNumberPrefab.AddComponent<DamageNumber>();
        damageNumberPrefab.transform.SetParent(transform);
        impactPrefab = new GameObject("ImpactPrefab");
        impactPrefab.SetActive(false);
        impactPrefab.AddComponent<ImpactEffect>();
        impactPrefab.transform.SetParent(transform);
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.RegisterPool(coinPrefab, 10);
            ObjectPool.Instance.RegisterPool(damageNumberPrefab, 8);
            ObjectPool.Instance.RegisterPool(impactPrefab, 6);
        }
    }
    public void AddCoins(int amount)
    {
        coins += amount;
        OnCoinsChanged?.Invoke(coins);
    }
    public void SpawnCoins(Vector3 position, int count = 1)
    {
        if (ObjectPool.Instance == null || coinPrefab == null) return;
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-0.5f, 0.5f),
                Random.Range(-0.5f, 0.5f),
                0f
            );
            GameObject coin = ObjectPool.Instance.Get(coinPrefab, position + offset, Quaternion.identity);
            CoinPickup cp = coin.GetComponent<CoinPickup>();
            if (cp != null) cp.SetValue(Random.Range(1, 4));
        }
    }
    public void ShowDamageNumber(Vector3 position, int damage, bool isPlayer = false)
    {
        if (ObjectPool.Instance == null || damageNumberPrefab == null) return;
        Color color = isPlayer ? new Color(1f, 0.3f, 0.3f) : new Color(1f, 1f, 0.3f);
        GameObject obj = ObjectPool.Instance.Get(damageNumberPrefab, position, Quaternion.identity);
        DamageNumber dn = obj.GetComponent<DamageNumber>();
        if (dn != null) dn.Show(damage, color, position);
    }
    public void SpawnImpact(Vector3 position, Color color)
    {
        if (ObjectPool.Instance == null || impactPrefab == null) return;
        GameObject obj = ObjectPool.Instance.Get(impactPrefab, position, Quaternion.identity);
        ImpactEffect ie = obj.GetComponent<ImpactEffect>();
        if (ie != null) ie.Play(position, color);
    }
    public void ShowUpgradeChoice()
    {
        if (upgradeActive) return;
        currentOptions.Clear();
        List<UpgradeOption> allOptions = GenerateAllUpgrades();
        for (int i = 0; i < 3 && allOptions.Count > 0; i++)
        {
            int idx = Random.Range(0, allOptions.Count);
            currentOptions.Add(allOptions[idx]);
            allOptions.RemoveAt(idx);
        }
        if (currentOptions.Count == 0) return;
        upgradeActive = true;
        Time.timeScale = 0f;
        if (PauseMenuManager.Instance != null)
            PauseMenuManager.Instance.SetUpgradeActive(true);
        CreateUpgradeUI();
    }
    private void Update()
    {
        if (!upgradeActive) return;
        if (Input.GetKeyDown(KeyCode.Alpha1) && currentOptions.Count >= 1) SelectUpgrade(0);
        if (Input.GetKeyDown(KeyCode.Alpha2) && currentOptions.Count >= 2) SelectUpgrade(1);
        if (Input.GetKeyDown(KeyCode.Alpha3) && currentOptions.Count >= 3) SelectUpgrade(2);
    }
    private void SelectUpgrade(int index)
    {
        if (index >= currentOptions.Count) return;
        currentOptions[index].apply?.Invoke();
        upgradeActive = false;
        Time.timeScale = 1f;
        if (upgradePanel != null) Destroy(upgradePanel);
        if (PauseMenuManager.Instance != null)
            PauseMenuManager.Instance.SetUpgradeActive(false);
        OnUpgradeSelected?.Invoke();
    }
    private void CreateUpgradeUI()
    {
        if (upgradePanel != null) Destroy(upgradePanel);
        upgradePanel = new GameObject("UpgradePanel");
        Canvas canvas = upgradePanel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        UnityEngine.UI.CanvasScaler scaler = upgradePanel.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        upgradePanel.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        GameObject bg = CreateUIElement("BG", upgradePanel.transform, Color.black * 0.7f);
        RectTransform bgrt = bg.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero;
        bgrt.anchorMax = Vector2.one;
        bgrt.sizeDelta = Vector2.zero;
        GameObject title = new GameObject("Title");
        title.transform.SetParent(upgradePanel.transform, false);
        UnityEngine.UI.Text titleText = title.AddComponent<UnityEngine.UI.Text>();
        titleText.text = "¡ELIGE UNA MEJORA!";
        titleText.fontSize = 42;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = new Color(1f, 0.9f, 0.3f);
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        RectTransform trt = title.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.1f, 0.75f);
        trt.anchorMax = new Vector2(0.9f, 0.9f);
        trt.sizeDelta = Vector2.zero;
        for (int i = 0; i < currentOptions.Count; i++)
        {
            float xStart = 0.05f + i * 0.31f;
            float xEnd = xStart + 0.28f;
            UpgradeOption opt = currentOptions[i];
            GameObject card = CreateUIElement($"Card{i}", upgradePanel.transform, new Color(0.12f, 0.12f, 0.18f, 0.95f));
            RectTransform crt = card.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(xStart, 0.15f);
            crt.anchorMax = new Vector2(xEnd, 0.72f);
            crt.sizeDelta = Vector2.zero;
            UnityEngine.UI.Outline outline = card.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = opt.color;
            outline.effectDistance = new Vector2(2, 2);
            GameObject keyLabel = new GameObject($"Key{i}");
            keyLabel.transform.SetParent(card.transform, false);
            UnityEngine.UI.Text keyText = keyLabel.AddComponent<UnityEngine.UI.Text>();
            keyText.text = $"[{i + 1}]";
            keyText.fontSize = 32;
            keyText.alignment = TextAnchor.MiddleCenter;
            keyText.color = opt.color;
            keyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform krt = keyLabel.GetComponent<RectTransform>();
            krt.anchorMin = new Vector2(0f, 0.8f);
            krt.anchorMax = new Vector2(1f, 1f);
            krt.sizeDelta = Vector2.zero;
            GameObject nameObj = new GameObject($"Name{i}");
            nameObj.transform.SetParent(card.transform, false);
            UnityEngine.UI.Text nameText = nameObj.AddComponent<UnityEngine.UI.Text>();
            nameText.text = opt.name;
            nameText.fontSize = 26;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.color = Color.white;
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform nrt = nameObj.GetComponent<RectTransform>();
            nrt.anchorMin = new Vector2(0.05f, 0.45f);
            nrt.anchorMax = new Vector2(0.95f, 0.75f);
            nrt.sizeDelta = Vector2.zero;
            GameObject descObj = new GameObject($"Desc{i}");
            descObj.transform.SetParent(card.transform, false);
            UnityEngine.UI.Text descText = descObj.AddComponent<UnityEngine.UI.Text>();
            descText.text = opt.description;
            descText.fontSize = 18;
            descText.alignment = TextAnchor.MiddleCenter;
            descText.color = new Color(0.7f, 0.7f, 0.7f);
            descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            RectTransform drt = descObj.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.05f, 0.08f);
            drt.anchorMax = new Vector2(0.95f, 0.45f);
            drt.sizeDelta = Vector2.zero;
        }
        GameObject instrObj = new GameObject("Instructions");
        instrObj.transform.SetParent(upgradePanel.transform, false);
        UnityEngine.UI.Text instrText = instrObj.AddComponent<UnityEngine.UI.Text>();
        instrText.text = "Presiona 1, 2 o 3 para elegir";
        instrText.fontSize = 16;
        instrText.alignment = TextAnchor.MiddleCenter;
        instrText.color = new Color(0.6f, 0.6f, 0.65f);
        instrText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        instrText.fontStyle = FontStyle.Italic;
        RectTransform instrRt = instrObj.GetComponent<RectTransform>();
        instrRt.anchorMin = new Vector2(0.3f, 0.04f);
        instrRt.anchorMax = new Vector2(0.7f, 0.12f);
        instrRt.sizeDelta = Vector2.zero;
    }
    private GameObject CreateUIElement(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        UnityEngine.UI.Image img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        return obj;
    }
    private List<UpgradeOption> GenerateAllUpgrades()
    {
        List<UpgradeOption> opts = new List<UpgradeOption>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        opts.Add(new UpgradeOption
        {
            name = "🗡️ Daño +25%",
            description = "Tus proyectiles hacen más daño",
            color = new Color(1f, 0.4f, 0.3f),
            apply = () =>
            {
                if (player != null)
                {
                    PlayerShooting ps = player.GetComponent<PlayerShooting>();
                    if (ps != null) ps.IncreaseDamage(5);
                }
            }
        });
        opts.Add(new UpgradeOption
        {
            name = "💨 Velocidad +20%",
            description = "Te mueves más rápido",
            color = new Color(0.3f, 0.8f, 1f),
            apply = () =>
            {
                if (player != null)
                {
                    PlayerController pc = player.GetComponent<PlayerController>();
                    if (pc != null) pc.SpeedMultiplier += 0.2f;
                }
            }
        });
        opts.Add(new UpgradeOption
        {
            name = "❤️ Vida +30",
            description = "Restaura y aumenta tu vida máxima",
            color = new Color(0.3f, 1f, 0.4f),
            apply = () =>
            {
                if (player != null)
                {
                    HealthSystem hs = player.GetComponent<HealthSystem>();
                    if (hs != null) { hs.IncreaseMaxHealth(30); hs.Heal(30); }
                }
            }
        });
        opts.Add(new UpgradeOption
        {
            name = "🔫 Cadencia +20%",
            description = "Disparas más rápido",
            color = new Color(1f, 0.7f, 0.2f),
            apply = () =>
            {
                if (player != null)
                {
                    PlayerShooting ps = player.GetComponent<PlayerShooting>();
                    if (ps != null) ps.IncreaseFireRate(0.05f);
                }
            }
        });
        opts.Add(new UpgradeOption
        {
            name = "👁️ Visión +30%",
            description = "Ves más lejos en la oscuridad",
            color = new Color(0.8f, 0.6f, 1f),
            apply = () =>
            {
                if (FogOfWarManager.Instance != null)
                    FogOfWarManager.Instance.IncreaseVisionRadius(1.5f);
            }
        });
        opts.Add(new UpgradeOption
        {
            name = "🛡️ Escudo",
            description = "Reduces el daño recibido un 20%",
            color = new Color(0.4f, 0.6f, 1f),
            apply = () =>
            {
                if (player != null)
                {
                    HealthSystem hs = player.GetComponent<HealthSystem>();
                    if (hs != null) hs.IncreaseDamageReduction(0.2f);
                }
            }
        });
        return opts;
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }
}
