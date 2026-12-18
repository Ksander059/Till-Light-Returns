using UnityEngine;

public class LinearRightGenerator : MonoBehaviour
{
    [Header("3 типа комнат")]
    public GameObject startRoom;       
    public GameObject[] middleRooms;  
    public GameObject endRoom;        

    [Header("Длина и ширина по X")]
    [Min(0)] public int middleCount = 4; 
    public float roomWidth = 24f;        

    [Header("Опции")]
    public bool destroyExistingStartRoom = true;

    private void Start()
    {
        Generate();
    }

    public void Generate()
    {
        if (destroyExistingStartRoom)
        {
            GameObject existingStart = GameObject.Find("Room_Start");
            if (existingStart != null)
            {
                Destroy(existingStart);
            }
        }

        float currentX = 0f;

        // 1. Стартовая комната (выход направо)
        if (startRoom != null)
        {
            Instantiate(startRoom, new Vector3(currentX, 0f, 0f), Quaternion.identity);
        }

        // 2. Средние комнаты (вход слева + выход справа)
        if (middleRooms != null && middleRooms.Length > 0)
        {
            for (int i = 0; i < middleCount; i++)
            {
                currentX += roomWidth;
                GameObject midPrefab = middleRooms[Random.Range(0, middleRooms.Length)];
                if (midPrefab != null)
                {
                    Instantiate(midPrefab, new Vector3(currentX, 0f, 0f), Quaternion.identity);
                }
            }
        }

        // 3. Финальная комната (вход слева)
        if (endRoom != null)
        {
            currentX += roomWidth;
            Instantiate(endRoom, new Vector3(currentX, 0f, 0f), Quaternion.identity);
        }
    }
}