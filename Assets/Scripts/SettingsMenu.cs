using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject settingsPanel;
    public Slider volumeSlider;
    public Toggle rayTracingToggle;

    [Header("Аудио")]
    public AudioMixer mainMixer; // Если нет микшера, можно использовать AudioListener.volume

    void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // Настраиваем слайдер громкости
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        // Шуточная настройка
        if (rayTracingToggle != null)
        {
            rayTracingToggle.onValueChanged.AddListener(OnRayTracingChanged);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        // Простейший способ регулировки громкости без AudioMixer
        AudioListener.volume = volume;
    }

    private void OnRayTracingChanged(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("Включена трассировка лучей! (Нет, это шутка)");
            // Можно добавить текст на экран, что это шутка
        }
        else
        {
            Debug.Log("Трассировка лучей выключена");
        }
    }
}