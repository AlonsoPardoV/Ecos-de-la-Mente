
using UnityEngine;
using TMPro;
using System.Collections;


public class KeyInteraction : MonoBehaviour
{
    public TMP_Text interactionText;
    public AudioSource pickupSound;

    private bool playerNearby = false;
    private bool collected = false;

    void Start()
    {
        GameProgress.HasKey = false;

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && !collected &&
            Input.GetKeyDown(KeyCode.E))
        {
            collected = true;
            GameProgress.HasKey = true;
        if (pickupSound != null && pickupSound.clip != null)
        {
            pickupSound.Play();
        }
            

        

            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;

            if (interactionText != null)
            {
                interactionText.text = "¡Has encontrado una llave!";
                interactionText.gameObject.SetActive(true);
                StartCoroutine(HideMessage());
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }

    IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(2.5f);

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}
