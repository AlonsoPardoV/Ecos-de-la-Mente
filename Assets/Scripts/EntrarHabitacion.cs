using UnityEngine;

public class EntrarHabitacion : MonoBehaviour
{
    public Transform puntoDentro; 
    public GameObject techoHabitacion; // <-- Arrastra aquí el objeto TechoHabitacion
    public AudioSource audioSource;
    public AudioClip sonidoPuerta;

    private bool jugadorCerca = false;
    private GameObject jugador;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            jugador = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
        }
    }

    private void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            if (puntoDentro != null && jugador != null)
            {
                if (audioSource != null && sonidoPuerta != null) 
                    audioSource.PlayOneShot(sonidoPuerta);

                // Teletransporta al jugador
                jugador.transform.position = puntoDentro.position;

                // Oculta el techo para revelar la habitación
                if (techoHabitacion != null)
                {   
                    techoHabitacion.SetActive(true); // Falso = Se oculta el techo (se ve la habitación)
                }
            
            }
        }
    }
}