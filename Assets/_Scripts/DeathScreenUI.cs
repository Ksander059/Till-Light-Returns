using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreenUI : MonoBehaviour
{
    public static DeathScreenUI Instance { get; private set; }

    [Header("Имя или индекс сцены главного меню")]
    public string mainMenuSceneName = "";
    public int mainMenuBuildIndex = 0;

    private GameObject deathPanel;
    private GameObject trackedPlayer;
    private bool wasPlayerSeen = false;
    private bool isDeadScreenShown = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        BuildDeathUI();
        deathPanel.SetActive(false);
    }

    private void Update()
    {
        if (isDeadScreenShown) return;

        if (trackedPlayer == null)
        {
            trackedPlayer = GameObject.FindGameObjectWithTag("Player");
            if (trackedPlayer != null)
            {
                wasPlayerSeen = true;
            }
        }

        if (wasPlayerSeen && (trackedPlayer == null || !trackedPlayer.activeInHierarchy))
        {
            ShowDeathScreen();
        }
    }

    public static void TriggerDeath()
    {
        if (Instance != null)
        {
            Instance.ShowDeathScreen();
        }
    }

    public void ShowDeathScreen()
    {
        if (isDeadScreenShown) return;
        isDeadScreenShown = true;

        if (deathPanel == null)
        {
            BuildDeathUI();
        }

        deathPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
            return;
        }

        if (SceneManager.sceneCountInBuildSettings > mainMenuBuildIndex)
        {
            SceneManager.LoadScene(mainMenuBuildIndex);
        }
    }

    private void BuildDeathUI()
    {
        Font font = GetDefaultFont();

        GameObject canvasGo = new GameObject("DeathScreenCanvas");
        canvasGo.transform.SetParent(transform, false);
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();

        deathPanel = new GameObject("DeathPanel");
        deathPanel.transform.SetParent(canvasGo.transform, false);
        Image panelImg = deathPanel.AddComponent<Image>();
        panelImg.color = new Color(0.12f, 0.02f, 0.02f, 0.88f);
        StretchFull(deathPanel.GetComponent<RectTransform>());

        GameObject msgGo = new GameObject("DeathText");
        msgGo.transform.SetParent(deathPanel.transform, false);
        Text msg = msgGo.AddComponent<Text>();
        msg.text = "Рыцарь погиб";
        msg.font = font;
        msg.fontSize = 68;
        msg.fontStyle = FontStyle.Bold;
        msg.color = new Color(1f, 0.35f, 0.35f);
        msg.alignment = TextAnchor.MiddleCenter;
        RectTransform msgRect = msgGo.GetComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0.5f, 0.62f);
        msgRect.anchorMax = new Vector2(0.5f, 0.62f);
        msgRect.sizeDelta = new Vector2(900f, 120f);
        msgRect.anchoredPosition = Vector2.zero;

        GameObject btnGo = new GameObject("MainMenuButton");
        btnGo.transform.SetParent(deathPanel.transform, false);
        Image btnImg = btnGo.AddComponent<Image>();
        btnImg.color = new Color(0.24f, 0.24f, 0.3f, 1f);

        Button btn = btnGo.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(ReturnToMainMenu);

        RectTransform btnRect = btnGo.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.42f);
        btnRect.anchorMax = new Vector2(0.5f, 0.42f);
        btnRect.sizeDelta = new Vector2(380f, 78f);
        btnRect.anchoredPosition = Vector2.zero;

        GameObject txtGo = new GameObject("Text");
        txtGo.transform.SetParent(btnGo.transform, false);
        Text txt = txtGo.AddComponent<Text>();
        txt.text = "В главное меню";
        txt.font = font;
        txt.fontSize = 30;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        StretchFull(txtGo.GetComponent<RectTransform>());

        EnsureEventSystem();
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        return font;
    }

    private static void EnsureEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
        GameObject esGo = new GameObject("EventSystem");
        esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
        esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }
}