using UnityEngine;

public class RoomMarkerBanner : MonoBehaviour
{
    public string message = "START"; // для финальной комнаты в инспекторе ставишь "END"
    public bool showOnce = true;

    private bool shown = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (showOnce && shown) return;
        if (!other.CompareTag("Player")) return;

        shown = true;
        if (RoomBannerUI.Instance != null)
        {
            RoomBannerUI.Instance.ShowBanner(message);
        }
    }
}