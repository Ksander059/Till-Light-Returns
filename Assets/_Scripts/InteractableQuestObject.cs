using UnityEngine;
using UnityEngine.UI;

public class InteractableQuestObject : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;

    private bool playerInRange = false;
    private GameObject floatingPrompt;
    private Text floatingText;
    private string currentStatusLine = "[E]  вест: поговорить (E)";

    private void Awake()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider2D>();
        }
        col.isTrigger = true;
        if (col.size.x < 3f || col.size.y < 3f)
        {
            col.size = new Vector2(5f, 5f);
        }

        CreateFloatingPrompt();
        RefreshPromptText();
    }

    private void Update()
    {
        RefreshPromptText();

        if (!playerInRange) return;

        if (Input.GetKeyDown(interactKey))
        {
            HandleInteract();
        }
    }

    private void HandleInteract()
    {
        if (KillQuest.Instance == null)
        {
            GameObject qm = new GameObject("QuestManager");
            qm.AddComponent<KillQuest>();
        }

        KillQuest quest = KillQuest.Instance;

        if (!quest.isCompleted)
        {
            currentStatusLine = $"Ќужно врагов: {quest.currentKills}/{quest.targetKills} (нажми E)";
        }
        else if (!quest.isTurnedIn)
        {
            quest.TurnInQuest();
            GiveSimpleReward();
            currentStatusLine = " вест выполнен! +25 HP";
        }
        else
        {
            currentStatusLine = " вест уже сдан!";
        }

        RefreshPromptText();
    }

    private void GiveSimpleReward()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        player.SendMessage("Heal", 25f, SendMessageOptions.DontRequireReceiver);
        player.SendMessage("Heal", 25, SendMessageOptions.DontRequireReceiver);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        if (floatingPrompt != null) floatingPrompt.SetActive(true);
        RefreshPromptText();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (floatingPrompt != null) floatingPrompt.SetActive(false);
    }

    private void CreateFloatingPrompt()
    {
        GameObject canvasGo = new GameObject("AltarPromptCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvasGo.transform.localPosition = new Vector3(0f, 3.2f, 0f);
        canvasGo.transform.localScale = new Vector3(0.03f, 0.03f, 1f);

        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 50;

        RectTransform cRect = canvasGo.GetComponent<RectTransform>();
        cRect.sizeDelta = new Vector2(520f, 90f);

        GameObject bgGo = new GameObject("Bg");
        bgGo.transform.SetParent(canvasGo.transform, false);
        Image bg = bgGo.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.78f);
        RectTransform bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        GameObject txtGo = new GameObject("Text");
        txtGo.transform.SetParent(canvasGo.transform, false);
        floatingText = txtGo.AddComponent<Text>();
        floatingText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (floatingText.font == null)
        {
            floatingText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        floatingText.fontSize = 28;
        floatingText.color = Color.yellow;
        floatingText.alignment = TextAnchor.MiddleCenter;

        RectTransform tRect = txtGo.GetComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.sizeDelta = Vector2.zero;

        floatingPrompt = canvasGo;
        floatingPrompt.SetActive(false);
    }

    private void RefreshPromptText()
    {
        if (floatingText == null) return;

        if (KillQuest.Instance != null)
        {
            if (KillQuest.Instance.isTurnedIn)
                currentStatusLine = "[E]  вест сдан";
            else if (KillQuest.Instance.isCompleted)
                currentStatusLine = "[E] —дать квест!";
            else
                currentStatusLine = $"[E]  вест: {KillQuest.Instance.currentKills}/{KillQuest.Instance.targetKills}";
        }

        floatingText.text = currentStatusLine;
    }
}