using System.Collections;
using UnityEngine;

// Cangrejo patrullero:
// - Camina de lado y da la vuelta al chocar con una pared o al llegar a un borde (no se cae).
// - Cada cierto tiempo se para, mira a un lado y al otro, y sigue.
// - Si el jugador le cae encima, muere y el jugador rebota. Si lo toca de lado, le quita una vida.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ControlCangrejo : MonoBehaviour
{
    [Header("Patrulla")]
    [SerializeField, Min(0.1f)] private float velocidad = 1.5f;
    [Tooltip("Capas que cuentan como suelo y pared")]
    [SerializeField] private LayerMask capaSuelo;
    [Tooltip("Hasta dónde mira hacia abajo delante de él para saber si hay suelo")]
    [SerializeField, Min(0.1f)] private float distanciaBorde = 0.6f;
    [Tooltip("Lo máximo que se aleja, a cada lado, del sitio donde lo pongas. Nunca pasa de ahí")]
    [SerializeField, Min(0.5f)] private float alcancePatrulla = 4f;

    [Header("Pausas")]
    [SerializeField, Min(0.5f)] private float segundosAndando = 4f;
    [SerializeField, Min(0.2f)] private float segundosParado = 1.6f;

    [Header("Derrotarlo")]
    [Tooltip("Fuerza con la que rebota el jugador al matarlo")]
    [SerializeField, Min(0f)] private float reboteJugador = 7f;

    private Rigidbody2D fisica;
    private Collider2D colision;
    private SpriteRenderer dibujo;
    private Animator animador;
    private int direccion = 1;     // 1 = derecha, -1 = izquierda
    private bool parado;
    private bool muerto;
    private float xInicial;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        colision = GetComponent<Collider2D>();
        dibujo = GetComponentInChildren<SpriteRenderer>();
        animador = GetComponent<Animator>();
    }

    private void Start()
    {
        xInicial = fisica.position.x;
        MirarHacia(direccion);
        StartCoroutine(PatrullaConPausas());
    }

    private void FixedUpdate()
    {
        if (muerto) return;

        if (parado)
        {
            fisica.linearVelocity = new Vector2(0f, fisica.linearVelocity.y);
            return;
        }

        Bounds cuerpo = colision.bounds;
        bool enSuelo = Physics2D.Raycast(cuerpo.center, Vector2.down, cuerpo.extents.y + 0.1f, capaSuelo);

        if (enSuelo)
        {
            // Pared delante
            bool hayPared = Physics2D.Raycast(cuerpo.center, Vector2.right * direccion, cuerpo.extents.x + 0.15f, capaSuelo);
            // Suelo delante (si no hay, es un borde)
            Vector2 delante = new Vector2(cuerpo.center.x + direccion * (cuerpo.extents.x + 0.05f), cuerpo.min.y + 0.1f);
            bool haySuelo = Physics2D.Raycast(delante, Vector2.down, distanciaBorde, capaSuelo);

            if (hayPared || !haySuelo)
            {
                direccion = -direccion;
                MirarHacia(direccion);
            }
        }

        // Si se ha alejado demasiado de su sitio, da la vuelta pase lo que pase
        float distancia = fisica.position.x - xInicial;
        if ((distancia > alcancePatrulla && direccion > 0) || (distancia < -alcancePatrulla && direccion < 0))
        {
            direccion = -direccion;
            MirarHacia(direccion);
        }

        fisica.linearVelocity = new Vector2(direccion * velocidad, fisica.linearVelocity.y);
    }

    private IEnumerator PatrullaConPausas()
    {
        while (!muerto)
        {
            yield return new WaitForSeconds(segundosAndando);

            parado = true;
            if (animador != null) animador.speed = 0f;

            // Mira a un lado y al otro, y vuelve a mirar hacia donde iba
            MirarHacia(-direccion);
            yield return new WaitForSeconds(segundosParado / 2f);
            MirarHacia(direccion);
            yield return new WaitForSeconds(segundosParado / 2f);

            if (animador != null) animador.speed = 1f;
            parado = false;
        }
    }

    // El dibujo original mira a la izquierda, así que se gira al ir a la derecha
    private void MirarHacia(int lado)
    {
        if (dibujo != null) dibujo.flipX = lado > 0;
    }

    private void OnCollisionEnter2D(Collision2D otro) => TocadoPorJugador(otro);
    private void OnCollisionStay2D(Collision2D otro) => TocadoPorJugador(otro);

    private void TocadoPorJugador(Collision2D otro)
    {
        if (muerto || !otro.gameObject.TryGetComponent(out MovimientoJugador jugador)) return;

        // Le ha caído encima: los pies del jugador están por encima de la mitad del cangrejo
        bool desdeArriba = otro.collider.bounds.min.y >= colision.bounds.center.y;

        if (desdeArriba)
        {
            Morir();
            if (jugador.TryGetComponent(out Rigidbody2D cuerpoJugador))
                cuerpoJugador.linearVelocity = new Vector2(cuerpoJugador.linearVelocity.x, reboteJugador);
        }
        else
        {
            jugador.QuitarVida();
        }
    }

    private void Morir()
    {
        muerto = true;
        colision.enabled = false;
        fisica.simulated = false;
        Destroy(gameObject, 0.05f);
    }
}
