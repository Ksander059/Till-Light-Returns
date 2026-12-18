using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Название или индекс сцены игры (если меню на отдельной сцене)")]
    public string gameSceneName = "";
    public int gameSceneBuildIndex = 1;

    private GameObject menuCanvasGo;

    private void Awake()
    {
        BuildMenuUI();
        SetMenuVisible(true);
    }

    private void Update()
    {
        if (menuCanvasGo != null && menuCanvasGo.activeSelf && Time.timeScale != 0f)
        {
            Time.timeScale = 0f;
        }
    }

    public void PlayGame()
    {
        SetMenuVisible(false);
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(gameSceneName) && Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
            return;
        }

        if (SceneManager.sceneCountInBuildSettings <= gameSceneBuildIndex || SceneManager.GetActiveScene().buildIndex == gameSceneBuildIndex)
        {
            return;
        }

        SceneManager.LoadScene(gameSceneBuildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetMenuVisible(bool visible)
    {
        if (menuCanvasGo != null)
        {
            menuCanvasGo.SetActive(visible);
        }
        Time.timeScale = visible ? 0f : 1f;
    }

    private void BuildMenuUI()
    {
        Font font = GetDefaultFont();

        menuCanvasGo = new GameObject("MainMenuCanvas");
        Canvas canvas = menuCanvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;

        CanvasScaler scaler = menuCanvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        menuCanvasGo.AddComponent<GraphicRaycaster>();

        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(menuCanvasGo.transform, false);
        Image bg = bgGo.AddComponent<Image>();
        bg.color = new Color(0.07f, 0.08f, 0.12f, 1f);
        StretchFull(bgGo.GetComponent<RectTransform>());

        GameObject titleGo = new GameObject("TitleText");
        titleGo.transform.SetParent(menuCanvasGo.transform, false);
        Text title = titleGo.AddComponent<Text>();
        title.text = "ГЛАВНОЕ МЕНЮ";
        title.font = font;
        title.fontSize = 64;
        title.fontStyle = FontStyle.Bold;
        title.color = Color.white;
        title.alignment = TextAnchor.MiddleCenter;
        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.7f);
        titleRect.anchorMax = new Vector2(0.5f, 0.7f);
        titleRect.sizeDelta = new Vector2(800f, 120f);
        titleRect.anchoredPosition = Vector2.zero;

        CreateButton(menuCanvasGo.transform, font, "Играть", new Vector2(0f, -20f), PlayGame);
        CreateButton(menuCanvasGo.transform, font, "Выйти", new Vector2(0f, -130f), QuitGame);

        EnsureEventSystem();
    }

    private void CreateButton(Transform parent, Font font, string label, Vector2 anchoredPos, UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnGo = new GameObject(label + "Button");
        btnGo.transform.SetParent(parent, false);

        Image img = btnGo.AddComponent<Image>();
        img.color = new Color(0.22f, 0.25f, 0.34f, 1f);

        Button btn = btnGo.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        RectTransform rect = btnGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(340f, 76f);
        rect.anchoredPosition = anchoredPos;

        GameObject txtGo = new GameObject("Text");
        txtGo.transform.SetParent(btnGo.transform, false);
        Text txt = txtGo.AddComponent<Text>();
        txt.text = label;
        txt.font = font;
        txt.fontSize = 32;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        StretchFull(txtGo.GetComponent<RectTransform>());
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