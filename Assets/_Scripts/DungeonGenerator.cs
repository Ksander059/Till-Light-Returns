using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Префабы комнат")]
    public GameObject startRoom;
    public GameObject roomTop;    // вход сверху (когда идём вниз)
    public GameObject roomBottom; // вход снизу (когда идём вверх)
    public GameObject roomLeft;   // вход слева (когда идём вправо)
    public GameObject roomRight;  // вход справа (когда идём влево)

    [Header("Настройки уровня")]
    [Min(2)] public int maxRooms = 10;
    public float stepX = 20f;
    public float stepY = 18f;

    private readonly HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();
    private readonly List<Vector2Int> placedRooms = new List<Vector2Int>();

    private void Start()
    {
        Generate();
    }

    public void Generate()
    {
        occupiedCells.Clear();
        placedRooms.Clear();

        Vector2Int startCell = Vector2Int.zero;
        occupiedCells.Add(startCell);
        placedRooms.Add(startCell);

        if (GameObject.Find("Room_Start") == null && startRoom != null)
        {
            Instantiate(startRoom, Vector3.zero, Quaternion.identity);
        }

        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        // 1-й шаг: ровно 1 случайное направление от стартовой комнаты
        Vector2Int firstDir = directions[Random.Range(0, directions.Length)];
        TrySpawnFromCell(startCell, firstDir);

        // Остальные комнаты: ветвимся от случайной уже созданной комнаты
        int safety = 0;
        while (placedRooms.Count < maxRooms && safety < 200)
        {
            safety++;

            Vector2Int baseCell = placedRooms[Random.Range(0, placedRooms.Count)];
            List<Vector2Int> freeDirs = new List<Vector2Int>();

            foreach (Vector2Int dir in directions)
            {
                if (!occupiedCells.Contains(baseCell + dir))
                {
                    freeDirs.Add(dir);
                }
            }

            if (freeDirs.Count == 0) continue;

            Vector2Int chosenDir = freeDirs[Random.Range(0, freeDirs.Count)];
            TrySpawnFromCell(baseCell, chosenDir);
        }
    }

    private void TrySpawnFromCell(Vector2Int baseCell, Vector2Int dir)
    {
        Vector2Int nextCell = baseCell + dir;
        if (occupiedCells.Contains(nextCell)) return;

        occupiedCells.Add(nextCell);
        placedRooms.Add(nextCell);

        GameObject prefab = GetPrefabForDirection(dir);
        if (prefab != null)
        {
            Vector3 worldPos = new Vector3(nextCell.x * stepX, nextCell.y * stepY, 0f);
            Instantiate(prefab, worldPos, Quaternion.identity);
        }
    }

    private GameObject GetPrefabForDirection(Vector2Int dir)
    {
        if (dir == Vector2Int.up) return roomBottom;
        if (dir == Vector2Int.down) return roomTop;
        if (dir == Vector2Int.right) return roomLeft;
        if (dir == Vector2Int.left) return roomRight;
        return null;
    }
}