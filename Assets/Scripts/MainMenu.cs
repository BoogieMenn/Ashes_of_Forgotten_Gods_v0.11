using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Загружаем сцену с интро-текстом
        SceneManager.LoadScene("01_IntroText");
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit(); // Работает только в собранном билде
    }
}
