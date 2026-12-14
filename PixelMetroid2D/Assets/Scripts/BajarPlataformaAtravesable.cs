using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Permite al jugador bajar a través de una plataforma atravesable
// pulsando ABAJO + SALTO mientras está de pie encima de ella.
// Se añade al objeto Jugador (junto a MovimientoJugador).
public class BajarPlataformaAtravesable : MonoBehaviour
{
    [Header("Entrada (las mismas acciones que usa MovimientoJugador)")]
    [SerializeField] private InputActionReference accionMover;
    [SerializeField] private InputActionReference accionSaltar;

    [Header("Detección")]
    [Tooltip("Capa donde están las plataformas atravesables")]
    [SerializeField] private LayerMask capaAtravesable;
    [Tooltip("Distancia del rayo hacia abajo para saber si hay plataforma bajo los pies")]
    [SerializeField, Min(0.1f)] private float distanciaDeteccion = 1.6f;
    [Tooltip("Cuánto hay que empujar hacia abajo para contar como 'abajo' (0 a 1)")]
    [SerializeField, Range(0.1f, 1f)] private float umbralAbajo = 0.5f;

    [Header("Caída")]
    [Tooltip("Segundos que el jugador ignora la plataforma para poder atravesarla")]
    [SerializeField, Min(0.05f)] private float segundosAtravesando = 0.4f;

    private Collider2D[] collidersJugador;
    private bool bajando;

    private void Awake()
    {
        collidersJugador = GetComponents<Collider2D>();
    }

    private void OnEnable()
    {
        if (accionMover == null || accionSaltar == null)
        {
            Debug.LogError("Asigna las acciones Mover y Saltar en BajarPlataformaAtravesable", this);
            enabled = false;
            return;
        }
        accionMover.action.Enable();
        accionSaltar.action.Enable();
    }

    private void Update()
    {
        if (bajando) return;

        if (!accionSaltar.action.WasPressedThisFrame()) return;

        Collider2D plataforma = PlataformaParaBajar();
        if (plataforma != null)
            StartCoroutine(AtravesarPlataforma(plataforma));
    }

    // MovimientoJugador lo consulta para no saltar cuando lo que se quiere es bajar
    public bool QuiereBajar()
    {
        return isActiveAndEnabled && (bajando || PlataformaParaBajar() != null);
    }

    // Devuelve la plataforma atravesable bajo los pies si se está pulsando ABAJO
    private Collider2D PlataformaParaBajar()
    {
        if (accionMover.action.ReadValue<Vector2>().y >= -umbralAbajo) return null;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, distanciaDeteccion, capaAtravesable);
        if (hit.collider == null) return null;

        // Solo atravesamos plataformas que tengan PlatformEffector2D (de un solo sentido)
        return hit.collider.GetComponent<PlatformEffector2D>() != null ? hit.collider : null;
    }

    private IEnumerator AtravesarPlataforma(Collider2D plataforma)
    {
        bajando = true;
        CambiarIgnorar(plataforma, true);

        yield return new WaitForSeconds(segundosAtravesando);

        CambiarIgnorar(plataforma, false);
        bajando = false;
    }

    private void CambiarIgnorar(Collider2D plataforma, bool ignorar)
    {
        if (plataforma == null) return;
        foreach (Collider2D c in collidersJugador)
            Physics2D.IgnoreCollision(c, plataforma, ignorar);
    }
}
