using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        used = true;
        RoomTeleportManager manager = FindObjectOfType<RoomTeleportManager>();
        if (manager != null)
        {
            manager.GoToNextRoom();
        }
    }
}