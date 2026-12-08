using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    public TextMeshProUGUI introText;
    public GameObject pressSpaceText; // Ссылка на нашу мигающую надпись

    public float typingSpeed = 0.05f;
    public float waitBeforeNextScene = 4f;
    public float waitBetweenParagraphs = 2f;

    private bool canSkip = false;
    private string fullText;

    void Start()
    {
        fullText = introText.text;
        introText.maxVisibleCharacters = 0;

        pressSpaceText.SetActive(false); // Скрываем подсказку в самом начале

        StartCoroutine(PlayIntro());
    }

    void Update()
    {
        // Теперь пропуск работает ТОЛЬКО на Пробел
        if (canSkip && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StopAllCoroutines();
            SceneManager.LoadScene("02_MentorRoom");
        }
    }

    IEnumerator PlayIntro()
    {
        yield return new WaitForSeconds(2f);
        canSkip = true;

        introText.ForceMeshUpdate();
        int totalCharacters = introText.textInfo.characterCount;

        for (int i = 0; i <= totalCharacters; i++)
        {
            introText.maxVisibleCharacters = i;

            if (i < totalCharacters && introText.textInfo.characterInfo[i].character == '\n')
            {
                yield return new WaitForSeconds(waitBetweenParagraphs);
            }
            else
            {
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        // Как только текст напечатался — включаем мигающую надпись
        pressSpaceText.SetActive(true);
    }
}