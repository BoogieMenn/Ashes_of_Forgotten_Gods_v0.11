using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;

public class TorchInteractable : MonoBehaviour
{
    [Header("Ссылки")]
    public GameObject fireObject;
    public Light2D torchLight;
    public SpriteRenderer promptSprite;
    public AudioSource audioSource;

    private bool isLit = false;
    private bool playerInRange = false;

    void Start()
    {
        if (fireObject != null) fireObject.SetActive(false);
        if (torchLight != null) torchLight.enabled = false;
        if (promptSprite != null) promptSprite.enabled = false;

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.Stop();
        }
    }

    void Update()
    {
        // Если игрок в зоне и нажимает Е
        if (playerInRange && !isLit)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                LightTorch();
            }
        }
    }

    void LightTorch()
    {
        isLit = true;
        if (fireObject != null) fireObject.SetActive(true);
        if (torchLight != null) torchLight.enabled = true;
        if (audioSource != null) audioSource.Play();
        if (promptSprite != null) promptSprite.enabled = false; // Убираем букву
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что в триггер вошел именно игрок (у него есть скрипт PlayerMovement)
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            playerInRange = true;
            if (!isLit && promptSprite != null)
                promptSprite.enabled = true; // Показываем букву
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            playerInRange = false;
            if (promptSprite != null)
                promptSprite.enabled = false; // Прячем букву
        }
    }
}