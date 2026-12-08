using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    public string PlayerName { get; private set; }
    public string PlayerGender { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            GenerateNewCharacter();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GenerateNewCharacter()
    {
        string[] maleNames = { "Эйден", "Кай", "Вальтер", "Гаррет", "Сайлас", "Роланд", "Эдвин", "Ланс", "Фредерик", "Бранд", "Кейн", "Оскар", "Феликс", "Годрик", "Рейн", "Тобиас", "Ульрих", "Хьюго", "Эдгар", "Виктор" };

        PlayerGender = "Мужчина";
        PlayerName = maleNames[Random.Range(0, maleNames.Length)];

        Debug.Log($"Сгенерирован новый Искатель: {PlayerName} ({PlayerGender})");
    }
}