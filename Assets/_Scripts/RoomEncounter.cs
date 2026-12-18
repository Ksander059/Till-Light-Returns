using System.Collections.Generic;
using UnityEngine;

public class RoomEncounter : MonoBehaviour
{
    [Header("Заглушки входов (включаются в бою, выключаются при победе)")]
    public GameObject[] doorBlockers; // перетащи сюда объекты-стены/двери, которые перекрывают левый и правый проход

    [Header("Враги в этой комнате")]
    public List<GameObject> enemies = new List<GameObject>(); // можно заполнить в инспекторе или заспавнить автоматически

    [Header("Автоспавн врагов (опционально)")]
    public GameObject enemyPrefab;      // например, префаб Slime
    public Transform[] spawnPoints;     // точки спавна внутри комнаты (если пусто — заспавнит рядом с центром комнаты)
    public int defaultSpawnCount = 2;

    private bool encounterStarted = false;
    private bool cleared = false;

    private void Start()
    {
        // На старте выходы открыты (заглушки выключены)
        SetBlockersActive(false);

        // Если префаб врага указан и список врагов пуст — создаём врагов внутри комнаты
        if (enemies.Count == 0 && enemyPrefab != null)
        {
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                foreach (Transform point in spawnPoints)
                {
                    if (point == null) continue;
                    GameObject e = Instantiate(enemyPrefab, point.position, Quaternion.identity, transform);
                    enemies.Add(e);
                }
            }
            else
            {
                for (int i = 0; i < defaultSpawnCount; i++)
                {
                    Vector3 offset = new Vector3((i - (defaultSpawnCount - 1) * 0.5f) * 2.5f, 0f, 0f);
                    GameObject e = Instantiate(enemyPrefab, transform.position + offset, Quaternion.identity, transform);
                    enemies.Add(e);
                }
            }
        }

        // Пока комната не активирована, можно держать врагов выключенными, чтобы не агрились издалека
        SetEnemiesActive(false);
    }

    private void Update()
    {
        if (!encounterStarted || cleared) return;

        // Чистим уничтоженных врагов (или тех, кто деактивировался при смерти)
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = enemies[i];
            if (enemy == null || !enemy.activeInHierarchy)
            {
                enemies.RemoveAt(i);
            }
        }

        // Все враги побеждены — открываем оба выхода
        if (enemies.Count == 0)
        {
            cleared = true;
            SetBlockersActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (encounterStarted || cleared) return;
        if (!other.CompareTag("Player")) return;

        encounterStarted = true;
        SetBlockersActive(true);
        SetEnemiesActive(true);
    }

    private void SetBlockersActive(bool state)
    {
        if (doorBlockers == null) return;
        foreach (GameObject blocker in doorBlockers)
        {
            if (blocker != null)
            {
                blocker.SetActive(state);
            }
        }
    }

    private void SetEnemiesActive(bool state)
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.SetActive(state);
            }
        }
    }
}