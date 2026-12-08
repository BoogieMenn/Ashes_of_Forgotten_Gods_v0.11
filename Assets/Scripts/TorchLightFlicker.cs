using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchLightFlicker : MonoBehaviour
{
    public Light2D torchLight;

    [Header("Настройки мерцания")]
    public float minIntensity = 1.5f;
    public float maxIntensity = 2.5f;
    public float flickerSpeed = 10f;

    private float targetIntensity;
    private float timer = 0f;

    void Start()
    {
        if (torchLight == null) torchLight = GetComponentInChildren<Light2D>();
        targetIntensity = Random.Range(minIntensity, maxIntensity);
    }

    void Update()
    {
        if (torchLight == null) return;

        timer += Time.deltaTime * flickerSpeed;

        // Если дошли до предела мерцания, выбираем новую цель
        if (timer >= 1f)
        {
            targetIntensity = Random.Range(minIntensity, maxIntensity);
            timer = 0f;
        }

        // Плавно (или резко) меняем интенсивность
        torchLight.intensity = Mathf.Lerp(torchLight.intensity, targetIntensity, Time.deltaTime * 5f);
    }
}