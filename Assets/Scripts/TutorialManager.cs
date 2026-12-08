using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [Header("UI Ёлементы")]
    public TextMeshProUGUI tutorialText; // —юда перетащи текст из Canvas

    private Coroutine currentHintCoroutine;

    void Start()
    {
        if (tutorialText != null) tutorialText.gameObject.SetActive(false);
    }

    // ћетод дл€ показа подсказки на заданное врем€
    public void ShowHint(string message, float duration)
    {
        if (tutorialText == null) return;

        if (currentHintCoroutine != null)
        {
            StopCoroutine(currentHintCoroutine);
        }
        currentHintCoroutine = StartCoroutine(HintRoutine(message, duration));
    }

    private IEnumerator HintRoutine(string message, float duration)
    {
        tutorialText.text = message;
        tutorialText.gameObject.SetActive(true);

        // ∆дем заданное врем€
        yield return new WaitForSeconds(duration);

        // —крываем
        tutorialText.gameObject.SetActive(false);
    }
}