using UnityEngine;
using UnityEngine.UI;

public class CompassDetector : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform relicTarget;
    public GameObject compassUI;
    public AudioSource beepSound;

    [Header("Настройки")]
    public float triggerDistance = 15f;

    [Header("Звук")]
    public float minPitch = 1.0f; // Начальная скорость (1 = нормальная)
    public float maxPitch = 2.0f; // Максимальная скорость (вблизи)
    public float minVolume = 0.1f; // Тихий звук вдалеке
    public float maxVolume = 1.0f; // Громкий звук вблизи

    private Image compassImage;
    private bool hasPlayedSound = false;

    void Start()
    {
        if (compassUI != null)
        {
            compassImage = compassUI.GetComponent<Image>();
            compassUI.SetActive(false);
        }
    }

    void Update()
    {
        if (relicTarget == null)
        {
            if (compassUI != null) compassUI.SetActive(false);
            if (beepSound != null) beepSound.Stop();
            return;
        }

        if (compassUI == null) return;

        float dist = Vector2.Distance(transform.position, relicTarget.position);

        if (dist < triggerDistance)
        {
            compassUI.SetActive(true);

            // Коэффициент приближения: 0 (далеко) -> 1 (близко)
            float proximity = 1f - (dist / triggerDistance);

            // Меняем прозрачность иконки
            if (compassImage != null)
            {
                float alpha = Mathf.Lerp(0.2f, 1f, proximity);
                compassImage.color = new Color(1, 1, 1, alpha);
            }

            // Настраиваем звук
            if (beepSound != null)
            {
                // Плавно повышаем громкость (от 0.1 до 1.0)
                beepSound.volume = Mathf.Lerp(minVolume, maxVolume, proximity);

                // Плавно повышаем скорость (от 1.0 до 2.0)
                beepSound.pitch = Mathf.Lerp(minPitch, maxPitch, proximity);

                if (!hasPlayedSound)
                {
                    beepSound.Play();
                    hasPlayedSound = true;
                }
            }
        }
        else
        {
            compassUI.SetActive(false);
            if (beepSound != null && hasPlayedSound)
            {
                beepSound.Stop();
                hasPlayedSound = false;
            }
        }
    }
}