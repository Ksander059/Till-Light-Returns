using System.Collections.Generic;
using UnityEngine;

public class RoomTemplates : MonoBehaviour
{
    [Header("Префабы комнат")]
    public GameObject startRoom;
    public GameObject roomTop;    // вход сверху
    public GameObject roomBottom; // вход снизу
    public GameObject roomLeft;   // вход слева
    public GameObject roomRight;  // вход справа

    [Header("Настройки сетки")]
    public int maxRooms = 12;
    [HideInInspector] public int spawnedRoomsCount = 0;
    public float stepX = 24f;
    public float stepY = 22f;

    private HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

    private void Start()
    {
        GenerateLevel();
    }

    private void GenerateLevel()
    {
        occupied.Clear();
        Vector2Int current = Vector2Int.zero;
        occupied.Add(current);

        // Стартовая комната уже на сцене в (0, 0), если её нет — создаём
        if (GameObject.Find("Room_Start") == null && startRoom != null)
        {
            Instantiate(startRoom, Vector3.zero, Quaternion.identity);
        }

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        for (int i = 1; i < maxRooms; i++)
        {
            List<Vector2Int> freeDirs = new List<Vector2Int>();
            foreach (var d in dirs)
            {
                if (!occupied.Contains(current + d))
                    freeDirs.Add(d);
            }

            if (freeDirs.Count == 0) break;

            Vector2Int chosenDir = freeDirs[Random.Range(0, freeDirs.Count)];
            Vector2Int nextPos = current + chosenDir;
            occupied.Add(nextPos);

            GameObject prefabToSpawn = GetPrefabForDirection(chosenDir);
            if (prefabToSpawn != null)
            {
                Vector3 worldPos = new Vector3(nextPos.x * stepX, nextPos.y * stepY, 0f);
                Instantiate(prefabToSpawn, worldPos, Quaternion.identity);
            }

            current = nextPos;
        }
    }

    private GameObject GetPrefabForDirection(Vector2Int dir)
    {
        if (dir == Vector2Int.up) return roomBottom;    // идём вверх -> нужна комната с входом снизу
        if (dir == Vector2Int.down) return roomTop;     // идём вниз -> нужна комната с входом сверху
        if (dir == Vector2Int.right) return roomLeft;   // идём вправо -> нужна комната с входом слева
        if (dir == Vector2Int.left) return roomRight;   // идём влево -> нужна комната с входом справа
        return null;
    }
}