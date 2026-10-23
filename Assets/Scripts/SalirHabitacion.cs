using UnityEngine;

public class SalirHabitacion : MonoBehaviour
{
    public Transform puntoAfuera; 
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
            if (puntoAfuera != null && jugador != null)
            {
                if (audioSource != null && sonidoPuerta != null) 
                    audioSource.PlayOneShot(sonidoPuerta);

                // Teletransporta al jugador afuera
                jugador.transform.position = puntoAfuera.position;

                // Vuelve a mostrar el techo para tapar la habitación
                
                if (techoHabitacion != null)
                {
                    techoHabitacion.SetActive(false); // Verdadero = Se muestra el techo (se tapa la habitación)
                }
            }
        }
    }
}