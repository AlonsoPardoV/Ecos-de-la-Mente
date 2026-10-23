using UnityEngine;

public class JugadorMovimiento2D : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidadMovimiento = 4f;

    [Header("Sprites de Dirección (Idle)")]
    public Sprite spriteFrente;   // Mirando hacia abajo (S)
    public Sprite spriteEspalda;  // Mirando hacia arriba (W)
    public Sprite spriteIzquierda;// Mirando a la izquierda (A)
    public Sprite spriteDerecha;  // Mirando a la derecha (D)

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movimiento;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Si hay un sprite de frente asignado, ponerlo por defecto
        if (spriteFrente != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = spriteFrente;
        }
    }

    private void Update()
    {
        // Capturar entrada del teclado (W, A, S, D / Flechas)
        movimiento.x = Input.GetAxisRaw("Horizontal");
        movimiento.y = Input.GetAxisRaw("Vertical");

        // Normalizar para que el movimiento diagonal no sea más rápido
        movimiento = movimiento.normalized;

        // Actualizar la vista del personaje según la dirección
        ActualizarSpriteDireccion();
    }

    private void FixedUpdate()
    {
        // Mover al personaje usando el Rigidbody2D
        rb.MovePosition(rb.position + movimiento * velocidadMovimiento * Time.fixedDeltaTime);
    }

    private void ActualizarSpriteDireccion()
    {
        if (spriteRenderer == null) return;

        // Priorizar la dirección en la que se está moviendo el jugador
        if (movimiento.y > 0)
        {
            if (spriteEspalda != null) spriteRenderer.sprite = spriteEspalda;
        }
        else if (movimiento.y < 0)
        {
            if (spriteFrente != null) spriteRenderer.sprite = spriteFrente;
        }
        else if (movimiento.x < 0)
        {
            if (spriteIzquierda != null) spriteRenderer.sprite = spriteIzquierda;
        }
        else if (movimiento.x > 0)
        {
            if (spriteDerecha != null) spriteRenderer.sprite = spriteDerecha;
        }
    }
}