using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel; // Сюда перетащи панель паузы (которая изначально выключена)

    private bool isPaused = false;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        // Проверяем нажатие Escape
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; // Останавливаем время в игре
        Debug.Log("Игра на паузе");
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; // Возобновляем время
        Debug.Log("Игра продолжается");
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f; // Обязательно сбрасываем время перед загрузкой сцены!
        SceneManager.LoadScene("00_SplashScreen"); // Или в главное меню, если оно будет
    }
}