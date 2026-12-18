using System.Collections.Generic;
using UnityEngine;

public class HorizontalDungeonGenerator : MonoBehaviour
{
    [Header("—тартова€ и финальна€ комнаты")]
    public GameObject startRoom;
    public GameObject bossRoom;

    [Header("ќбычные комнаты по типам (можно класть по 1 и больше)")]
    public GameObject[] combatRooms; // комнаты с врагами
    public GameObject[] chestRooms;  // комнаты с сундуками
    public GameObject[] shopRooms;   // комнаты магазина
    public GameObject[] otherRooms;  // прочее (событи€, отдыхалки и т.д.)

    [Header("ƒлина забега и шаг по X")]
    [Min(1)] public int minMiddleRooms = 4;
    [Min(2)] public int maxMiddleRooms = 7;
    public float roomSpacing = 24f;      // рассто€ние между обычными комнатами по X
    public float bossExtraSpacing = 8f;  // доп. сдвиг, если комната босса больше обычной

    private void Start()
    {
        Generate();
    }

    public void Generate()
    {
        float currentX = 0f;

        // 1. —тарт в (0, 0, 0), если его ещЄ нет на сцене
        if (GameObject.Find("Room_Start") == null && startRoom != null)
        {
            Instantiate(startRoom, Vector3.zero, Quaternion.identity);
        }

        // 2. —лучайное количество комнат между стартом и боссом
        int count = Random.Range(minMiddleRooms, maxMiddleRooms + 1);

        // —обираем доступные пулы комнат, чтобы не падало, если какой-то массив пуст
        List<GameObject[]> pools = new List<GameObject[]>();
        if (combatRooms != null && combatRooms.Length > 0) pools.Add(combatRooms);
        if (chestRooms != null && chestRooms.Length > 0) pools.Add(chestRooms);
        if (shopRooms != null && shopRooms.Length > 0) pools.Add(shopRooms);
        if (otherRooms != null && otherRooms.Length > 0) pools.Add(otherRooms);

        bool shopSpawned = false;

        for (int i = 0; i < count; i++)
        {
            currentX += roomSpacing;

            GameObject chosenPrefab = PickRoomPrefab(pools, ref shopSpawned, i, count);
            if (chosenPrefab != null)
            {
                Instantiate(chosenPrefab, new Vector3(currentX, 0f, 0f), Quaternion.identity);
            }
        }

        // 3. —ама€ последн€€ комната Ч босс
        if (bossRoom != null)
        {
            currentX += roomSpacing + bossExtraSpacing;
            Instantiate(bossRoom, new Vector3(currentX, 0f, 0f), Quaternion.identity);
        }
    }

    private GameObject PickRoomPrefab(List<GameObject[]> pools, ref bool shopSpawned, int index, int total)
    {
        if (pools.Count == 0) return null;

        // ћагазин стараемс€ ставить ближе к середине/второй половине забега и не чаще 1 раза за уровень
        if (!shopSpawned && shopRooms != null && shopRooms.Length > 0 && index >= total / 2 && Random.value < 0.45f)
        {
            shopSpawned = true;
            return shopRooms[Random.Range(0, shopRooms.Length)];
        }

        GameObject[] pool = pools[Random.Range(0, pools.Count)];
        return pool[Random.Range(0, pool.Length)];
    }
}