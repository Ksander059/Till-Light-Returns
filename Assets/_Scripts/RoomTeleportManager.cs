using UnityEngine;

public class RoomTeleportManager : MonoBehaviour
{
    [Header("Список комнат")]
    public GameObject[] roomPrefabs; // перетащи сюда все свои комнаты (Room_B, Room_Top, Room_Left, Room_Right и т.д.)

    [Header("Игрок")]
    public Transform player;

    [Header("Стартовая комната")]
    public GameObject currentRoom; // если Room_Start уже стоит на сцене — перетащи её сюда

    private void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    public void GoToNextRoom()
    {
        if (roomPrefabs == null || roomPrefabs.Length == 0) return;

        // Удаляем старую комнату
        if (currentRoom != null)
        {
            Destroy(currentRoom);
        }

        // Выбираем случайную новую комнату и ставим ровно в (0, 0, 0)
        int rand = Random.Range(0, roomPrefabs.Length);
        currentRoom = Instantiate(roomPrefabs[rand], Vector3.zero, Quaternion.identity);

        // Переносим игрока в центр новой комнаты (или в её SpawnPoint_Player, если сделаешь)
        if (player != null)
        {
            Transform spawnPoint = currentRoom.transform.Find("SpawnPoint_Player");
            if (spawnPoint != null)
            {
                player.position = spawnPoint.position;
            }
            else
            {
                player.position = Vector3.zero;
            }
        }
    }
}