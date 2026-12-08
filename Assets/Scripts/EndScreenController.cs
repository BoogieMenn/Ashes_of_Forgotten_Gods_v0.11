using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndScreenController : MonoBehaviour
{
    void Update()
    {
        // Если нажали Пробел
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // Возвращаемся в главное меню (или закрываем игру)
            SceneManager.LoadScene("00_SplashScreen");

            // Если хочешь, чтобы игра закрывалась полностью, раскомментируй строку ниже:
            // Application.Quit(); 
        }
    }
}