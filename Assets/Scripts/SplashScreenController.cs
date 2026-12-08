using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Важно!

public class SplashScreenController : MonoBehaviour
{
    void Update()
    {
        // Проверяем, нажата ли любая клавиша через новую систему
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("01_IntroText");
        }
    }
}