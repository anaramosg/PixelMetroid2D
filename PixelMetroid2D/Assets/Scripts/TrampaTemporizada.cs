using UnityEngine;

// Trampa que sale y se esconde sola, siguiendo un ciclo (por ejemplo, una estalactita
// que sale del techo). Cuando está fuera, si toca al jugador le quita una vida.
// Se esconde "hacia arriba", detrás del techo. Necesita un Collider2D marcado como "Is Trigger".
[RequireComponent(typeof(Collider2D))]
public class TrampaTemporizada : MonoBehaviour
{
    [Header("Ciclo (en segundos)")]
    [SerializeField, Min(0.1f)] private float tiempoEscondida = 2f;
    [Tooltip("Avisa antes de salir: asoma un poco y tiembla")]
    [SerializeField, Min(0f)] private float tiempoAviso = 0.8f;
    [SerializeField, Min(0.1f)] private float tiempoFuera = 1.2f;
    [Tooltip("Retrasa el ciclo, para que varias trampas no salgan a la vez")]
    [SerializeField, Min(0f)] private float desfase;

    [Header("Movimiento")]
    [Tooltip("Cuánto sube para esconderse (más o menos lo que mide el dibujo)")]
    [SerializeField, Min(0.1f)] private float distanciaEscondida = 2f;
    [SerializeField, Min(0.01f)] private float tiempoSalida = 0.15f;
    [SerializeField, Min(0.01f)] private float tiempoEntrada = 0.4f;
    [SerializeField, Min(0f)] private float intensidadTemblor = 0.04f;

    private Collider2D zonaDano;
    private Vector3 posicionFuera;
    private Vector3 posicionEscondida;

    private void Awake()
    {
        zonaDano = GetComponent<Collider2D>();
    }

    private void Start()
    {
        // Donde la colocas en la escena es donde queda cuando está fuera
        posicionFuera = transform.position;
        posicionEscondida = posicionFuera + Vector3.up * distanciaEscondida;
        zonaDano.enabled = false;
    }

    private void Update()
    {
        float ciclo = tiempoEscondida + tiempoAviso + tiempoFuera;
        float momento = Mathf.Repeat(Time.timeSinceLevelLoad - desfase, ciclo);
        bool peligrosa = false;

        if (momento < tiempoEscondida)
        {
            transform.position = posicionEscondida;
        }
        else if (momento < tiempoEscondida + tiempoAviso)
        {
            // Asoma un poco y tiembla
            Vector3 asomada = Vector3.Lerp(posicionEscondida, posicionFuera, 0.15f);
            transform.position = asomada + Vector3.right * Random.Range(-intensidadTemblor, intensidadTemblor);
        }
        else
        {
            float dentro = momento - tiempoEscondida - tiempoAviso;
            if (dentro < tiempoSalida)
                transform.position = Vector3.Lerp(posicionEscondida, posicionFuera, dentro / tiempoSalida);
            else if (dentro > tiempoFuera - tiempoEntrada)
                transform.position = Vector3.Lerp(posicionFuera, posicionEscondida, (dentro - (tiempoFuera - tiempoEntrada)) / tiempoEntrada);
            else
                transform.position = posicionFuera;

            // Solo hace daño mientras está claramente fuera
            peligrosa = dentro > tiempoSalida * 0.5f && dentro < tiempoFuera - tiempoEntrada * 0.5f;
        }

        zonaDano.enabled = peligrosa;
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (otro.TryGetComponent(out MovimientoJugador jugador))
            jugador.QuitarVida();
    }
}
