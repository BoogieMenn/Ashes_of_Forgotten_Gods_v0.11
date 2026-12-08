using UnityEngine;

public class HintTrigger : MonoBehaviour
{
    [TextArea(3, 5)]
    public string hintText = "Текст подсказки"; // Текст, который появится
    public float duration = 5f; // Сколько секунд висит подсказка

    private bool hasShown = false; // Показывать только один раз

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null && !hasShown)
        {
            hasShown = true;
            TutorialManager manager = FindFirstObjectByType<TutorialManager>();
            if (manager != null)
            {
                manager.ShowHint(hintText, duration);
            }
        }
    }
}