using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class RelicPickup : MonoBehaviour
{
    [Header("Ссылки")]
    public SpriteRenderer promptSprite;
    public GameObject foundPanel;

    private bool isPickedUp = false;
    private bool playerInRange = false;

    void Start()
    {
        if (promptSprite != null) promptSprite.enabled = false;
        if (foundPanel != null) foundPanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && !isPickedUp)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                PickUp();
            }
        }
    }

    public void PickUp()
    {
        isPickedUp = true;
        if (promptSprite != null) promptSprite.enabled = false;
        if (foundPanel != null) foundPanel.SetActive(true);

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<BoxCollider2D>().enabled = false;

        // Убрали Invoke("ReturnToHub", 3f);
    }

    // Этот метод привязан к кнопке "Выйти"
    public void ReturnToHub()
    {
        SceneManager.LoadScene("05_EndScreen");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            playerInRange = true;
            if (!isPickedUp && promptSprite != null)
                promptSprite.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            playerInRange = false;
            if (promptSprite != null)
                promptSprite.enabled = false;
        }
    }
}