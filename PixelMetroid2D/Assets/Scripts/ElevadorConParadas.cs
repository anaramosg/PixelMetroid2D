using UnityEngine;

// Ascensor con varias paradas. Sube y baja solo, sin esperar al jugador:
// se para unos segundos en cada parada y sigue hacia la siguiente.
// Al llegar a la última parada da la vuelta.
// Si "activo" está apagado, no se mueve (después lo encenderá un interruptor).
[RequireComponent(typeof(Rigidbody2D))]
public class ElevadorConParadas : MonoBehaviour
{
    [Tooltip("Los puntos donde se para, de abajo a arriba. Empieza en la primera.")]
    [SerializeField] private Transform[] paradas;
    [SerializeField, Min(0.1f)] private float velocidad = 2f;
    [Tooltip("Segundos que se queda parado en cada parada")]
    [SerializeField, Min(0f)] private float esperaEnParada = 2f;
    [Tooltip("Apágalo si quieres que un interruptor lo active más tarde")]
    [SerializeField] private bool activo = true;

    private Rigidbody2D fisica;
    private int destino;
    private int sentido = 1;       // 1 = hacia arriba, -1 = hacia abajo
    private float tiempoParado;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (paradas == null || paradas.Length < 2)
        {
            Debug.LogError("Asigna al menos dos paradas al ascensor", this);
            enabled = false;
            return;
        }
        fisica.position = paradas[0].position;
        destino = 0;   // empieza parado en la primera parada
    }

    // Lo usará el interruptor
    public void Activar() => activo = true;

    private void FixedUpdate()
    {
        if (!activo) return;

        Vector2 punto = paradas[destino].position;

        // Si ya está en la parada, espera y luego elige la siguiente
        if (Vector2.Distance(fisica.position, punto) < 0.01f)
        {
            tiempoParado += Time.fixedDeltaTime;
            if (tiempoParado >= esperaEnParada)
            {
                tiempoParado = 0f;
                if (destino + sentido < 0 || destino + sentido >= paradas.Length)
                    sentido = -sentido;
                destino += sentido;
            }
            return;
        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, punto, velocidad * Time.fixedDeltaTime));
    }
}
