using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KillQuest : MonoBehaviour
{
    public static KillQuest Instance { get; private set; }

    [Header("Настройки квеста")]
    public string questTitle = "Зачистка";
    public int targetKills = 3;
    public int currentKills = 0;
    public bool isCompleted = false;
    public bool isTurnedIn = false;

    private Text progressLabel;
    private readonly HashSet<int> trackedEnemyIds = new HashSet<int>();
    private readonly HashSet<int> countedEnemyIds = new HashSet<int>();
    private float lastManualKillTime = -10f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        EnsureQuestHud();
        UpdateHud();
    }

    private void Update()
    {
        if (isCompleted) return;

        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        for (int i = 0; i < allObjects.Length; i++)
        {
            GameObject obj = allObjects[i];
            if (obj == null) continue;

            int id = obj.GetInstanceID();
            if (trackedEnemyIds.Contains(id)) continue;

            string lowerName = obj.name.ToLower();
            bool looksLikeEnemy = obj.CompareTag("Enemy") || lowerName.Contains("slime") || lowerName.Contains("enemy");
            if (!looksLikeEnemy) continue;

            trackedEnemyIds.Add(id);
            StartCoroutine(WatchEnemyDeath(obj, id));
        }
    }

    private System.Collections.IEnumerator WatchEnemyDeath(GameObject enemy, int id)
    {
        while (enemy != null && enemy.activeInHierarchy)
        {
            yield return null;
        }

        // Если в этом же кадре убийство уже засчитали вручную — не дублируем
        if (Time.unscaledTime - lastManualKillTime < 0.05f)
            yield break;

        AddKillInternal(id);
    }

    public void RegisterKill()
    {
        lastManualKillTime = Time.unscaledTime;
        AddKillInternal(-1);
    }

    private void AddKillInternal(int enemyId)
    {
        if (isCompleted) return;

        if (enemyId != -1)
        {
            if (countedEnemyIds.Contains(enemyId)) return;
            countedEnemyIds.Add(enemyId);
        }

        currentKills++;
        if (currentKills >= targetKills)
        {
            currentKills = targetKills;
            isCompleted = true;
        }

        UpdateHud();
    }

    public void TurnInQuest()
    {
        if (!isCompleted || isTurnedIn) return;
        isTurnedIn = true;
        UpdateHud();
    }

    private void EnsureQuestHud()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGo = new GameObject("QuestCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
        }

        Transform existing = canvas.transform.Find("QuestProgressBox");
        if (existing != null)
        {
            progressLabel = existing.GetComponentInChildren<Text>();
            return;
        }

        GameObject panel = new GameObject("QuestProgressBox");
        panel.transform.SetParent(canvas.transform, false);

        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.82f);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-20f, -20f);
        panelRect.sizeDelta = new Vector2(310f, 74f);

        GameObject textGo = new GameObject("QuestProgressText");
        textGo.transform.SetParent(panel.transform, false);

        progressLabel = textGo.AddComponent<Text>();
        progressLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (progressLabel.font == null)
        {
            progressLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        progressLabel.fontSize = 18;
        progressLabel.color = Color.white;
        progressLabel.alignment = TextAnchor.MiddleLeft;

        RectTransform textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(14f, 8f);
        textRect.offsetMax = new Vector2(-14f, -8f);
    }

    public void UpdateHud()
    {
        if (progressLabel == null)
        {
            EnsureQuestHud();
        }
        if (progressLabel == null) return;

        if (isTurnedIn)
        {
            progressLabel.text = $"{questTitle}: СДАН ({currentKills}/{targetKills})\nНаграда получена!";
            progressLabel.color = new Color(0.45f, 1f, 0.55f);
        }
        else if (isCompleted)
        {
            progressLabel.text = $"{questTitle}: {currentKills}/{targetKills} (ГОТОВО)\nПодойди к алтарю и нажми [E]";
            progressLabel.color = new Color(1f, 0.9f, 0.35f);
        }
        else
        {
            progressLabel.text = $"{questTitle}: {currentKills}/{targetKills}\nУбей врагов и нажми [E] у алтаря";
            progressLabel.color = Color.white;
        }
    }
}