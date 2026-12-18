using UnityEngine;

// Pulpo patrullero sencillo: va de un punto a otro (a la derecha de donde lo pongas) y vuelve.
// Además da la vuelta si tiene una pared delante o si no hay suelo delante, así que no se sale de su zona.
// Si el jugador le cae encima, muere y el jugador rebota. Si lo toca de lado, le quita una vida.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ControlPulpo : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float velocidad = 1.5f;
    [Tooltip("Hasta dónde camina hacia la derecha desde donde lo pongas")]
    [SerializeField, Min(0.5f)] private float distancia = 3.5f;
    [Tooltip("Capas que cuentan como suelo y pared. Si está vacío usa Suelo y Atravesable")]
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField, Min(0f)] private float reboteJugador = 7f;

    private Rigidbody2D fisica;
    private Collider2D colision;
    private SpriteRenderer dibujo;
    private float xInicial;
    private float xFinal;
    private bool haciaFinal = true;
    private bool muerto;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        colision = GetComponent<Collider2D>();
        dibujo = GetComponentInChildren<SpriteRenderer>();
        if (capaSuelo.value == 0)
            capaSuelo = LayerMask.GetMask("Suelo", "Atravesable");
    }

    private void Start()
    {
        xInicial = fisica.position.x;
        xFinal = xInicial + distancia;
    }

    private void FixedUpdate()
    {
        if (muerto) return;

        float objetivo = haciaFinal ? xFinal : xInicial;
        if (Mathf.Abs(fisica.position.x - objetivo) < 0.1f)
        {
            haciaFinal = !haciaFinal;
            objetivo = haciaFinal ? xFinal : xInicial;
        }

        float direccion = Mathf.Sign(objetivo - fisica.position.x);

        // Si tiene pared o vacío delante, da la vuelta
        if (HayPared(direccion) || !HaySuelo(direccion))
        {
            haciaFinal = !haciaFinal;
            direccion = -direccion;
        }

        fisica.linearVelocity = new Vector2(direccion * velocidad, fisica.linearVelocity.y);
        dibujo.flipX = direccion > 0;
    }

    private bool HayPared(float direccion)
    {
        Bounds cuerpo = colision.bounds;
        return Physics2D.Raycast(cuerpo.center, Vector2.right * direccion, cuerpo.extents.x + 0.15f, capaSuelo);
    }

    private bool HaySuelo(float direccion)
    {
        Bounds cuerpo = colision.bounds;
        Vector2 delante = new Vector2(cuerpo.center.x + direccion * (cuerpo.extents.x + 0.05f), cuerpo.min.y + 0.1f);
        return Physics2D.Raycast(delante, Vector2.down, 0.6f, capaSuelo);
    }

    private void OnCollisionEnter2D(Collision2D otro) => TocadoPorJugador(otro);
    private void OnCollisionStay2D(Collision2D otro) => TocadoPorJugador(otro);

    private void TocadoPorJugador(Collision2D otro)
    {
        if (muerto || !otro.gameObject.TryGetComponent(out MovimientoJugador jugador)) return;

        bool desdeArriba = otro.collider.bounds.min.y >= colision.bounds.center.y;

        if (desdeArriba)
        {
            muerto = true;
            colision.enabled = false;
            fisica.simulated = false;
            if (jugador.TryGetComponent(out Rigidbody2D cuerpoJugador))
                cuerpoJugador.linearVelocity = new Vector2(cuerpoJugador.linearVelocity.x, reboteJugador);
            Destroy(gameObject, 0.05f);
        }
        else
        {
            jugador.QuitarVida();
        }
    }
}
