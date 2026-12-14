using System.Collections;
using UnityEngine;

// Plataforma que se derrumba cuando el jugador la pisa:
// 1) avisa (tiembla y cambia de color), 2) cae tras un retraso, 3) se regenera pasado un tiempo.
// Se añade al objeto de la plataforma (necesita Collider2D y, mejor, SpriteRenderer).
[RequireComponent(typeof(Collider2D))]
public class PlataformaDerrumbable : MonoBehaviour
{
    [Header("Tiempos")]
    [Tooltip("Segundos que avisa (tiembla) desde que se pisa hasta que cae")]
    [SerializeField, Min(0.05f)] private float retrasoCaida = 0.6f;
    [Tooltip("Segundos que tarda en reaparecer desde que cae")]
    [SerializeField, Min(0.1f)] private float tiempoRegeneracion = 3f;

    [Header("Aviso")]
    [SerializeField] private Color colorAviso = new Color(1f, 0.6f, 0.4f);
    [Tooltip("Cuánto se mueve al temblar (en unidades de Unity)")]
    [SerializeField, Min(0f)] private float intensidadTemblor = 0.05f;

    [Header("Caída (solo visual)")]
    [SerializeField, Min(0f)] private float velocidadCaida = 8f;
    [SerializeField, Min(0f)] private float segundosCayendo = 0.5f;

    [Tooltip("Margen para considerar que el jugador está encima y no de lado")]
    [SerializeField, Min(0f)] private float margenSuperficie = 0.1f;

    private Collider2D colision;
    private SpriteRenderer[] sprites;
    private Vector3 posicionOriginal;
    private Color[] coloresOriginales;
    private bool activada;

    private void Awake()
    {
        colision = GetComponent<Collider2D>();
        // Vale tanto un solo sprite como varios hijos (una plataforma de varias baldosas)
        sprites = GetComponentsInChildren<SpriteRenderer>();
        posicionOriginal = transform.position;
        coloresOriginales = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            coloresOriginales[i] = sprites[i].color;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (activada) return;
        if (collision.gameObject.GetComponent<MovimientoJugador>() == null) return;
        if (!PisadaDesdeArriba(collision)) return;

        StartCoroutine(Derrumbar());
    }

    // Comprueba que el punto de contacto está en la parte de arriba de la plataforma
    private bool PisadaDesdeArriba(Collision2D collision)
    {
        float techo = colision.bounds.max.y;
        foreach (ContactPoint2D punto in collision.contacts)
        {
            if (punto.point.y >= techo - margenSuperficie)
                return true;
        }
        return false;
    }

    private IEnumerator Derrumbar()
    {
        activada = true;

        // 1) Aviso: cambia de color y tiembla
        foreach (SpriteRenderer s in sprites) s.color = colorAviso;
        float t = 0f;
        while (t < retrasoCaida)
        {
            Vector2 sacudida = Random.insideUnitCircle * intensidadTemblor;
            transform.position = posicionOriginal + (Vector3)sacudida;
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = posicionOriginal;

        // 2) Cae: deja de ser sólida y se ve cómo baja
        colision.enabled = false;
        t = 0f;
        while (t < segundosCayendo)
        {
            transform.position += Vector3.down * velocidadCaida * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        foreach (SpriteRenderer s in sprites) s.enabled = false;

        // 3) Espera y se regenera en su sitio
        yield return new WaitForSeconds(Mathf.Max(0f, tiempoRegeneracion - segundosCayendo));

        transform.position = posicionOriginal;
        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i].color = coloresOriginales[i];
            sprites[i].enabled = true;
        }
        colision.enabled = true;
        activada = false;
    }
}
