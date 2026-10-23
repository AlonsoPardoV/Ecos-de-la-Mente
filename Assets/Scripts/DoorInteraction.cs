
using UnityEngine;
using TMPro;

public class DoorInteraction : MonoBehaviour
{
    public TMP_Text interactionText;
    public AudioSource doorSound;
    public Collider2D blockingCollider;
    public SpriteRenderer doorRenderer;

    private bool playerNearby = false;
    private bool isOpen = false;

    void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!playerNearby || isOpen ||
            !Input.GetKeyDown(KeyCode.E))
            return;

        if (!GameProgress.HasKey)
        {
            ShowMessage("Parece estar cerrado");

            if (doorSound != null && doorSound.clip != null)
                doorSound.Play();

            return;
        }

        isOpen = true;

        if (blockingCollider != null)
            blockingCollider.enabled = false;

        if (doorRenderer != null)
            doorRenderer.enabled = false;

        ShowMessage("Has abierto la puerta");

        if (doorSound != null && doorSound.clip != null)
            doorSound.Play();
    }

    void ShowMessage(string message)
    {
        if (interactionText != null)
        {
            interactionText.text = message;
            interactionText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), 2.5f);
        }
    }

    void HideMessage()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            HideMessage();
        }
    }
}
