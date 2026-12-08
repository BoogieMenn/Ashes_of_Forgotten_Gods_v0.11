using UnityEngine;

public class TextBlink : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public float speed = 2f; // Скорость мигания

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        // Если компонента нет, добавим его автоматически
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    void Update()
    {
        // Плавно меняем прозрачность от 0 до 1
        canvasGroup.alpha = Mathf.PingPong(Time.time * speed, 1f);
    }
}