using System.Collections;
using TMPro;
using UnityEngine;

public class RoomBannerUI : MonoBehaviour
{
    public static RoomBannerUI Instance { get; private set; }

    [Header("UI элементы")]
    public GameObject bannerPanel; // панель или объект с текстом
    public TMP_Text bannerText;    // TextMeshPro текст
    public float showDuration = 2f;

    private Coroutine hideRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (bannerPanel != null)
        {
            bannerPanel.SetActive(false);
        }
    }

    public void ShowBanner(string message)
    {
        if (bannerPanel == null || bannerText == null) return;

        bannerText.text = message;
        bannerPanel.SetActive(true);

        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
        }
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showDuration);
        if (bannerPanel != null)
        {
            bannerPanel.SetActive(false);
        }
    }
}