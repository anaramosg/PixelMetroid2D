using UnityEngine;

// Plataforma que aparece y desaparece siguiendo un patrón.
// Parpadea un poco antes de desaparecer. Se pone en el objeto de la plataforma.
[RequireComponent(typeof(Collider2D))]
public class PlataformaIntermitente : MonoBehaviour
{
    [Header("Patrón (en segundos)")]
    [SerializeField, Min(0.5f)] private float tiempoVisible = 3f;
    [SerializeField, Min(0.1f)] private float tiempoOculto = 1.5f;
    [Tooltip("Retrasa el ciclo, para que no desaparezcan todas a la vez")]
    [SerializeField, Min(0f)] private float desfase;

    [Header("Aviso")]
    [Tooltip("Cuánto rato parpadea antes de desaparecer")]
    [SerializeField, Min(0f)] private float segundosAviso = 1f;
    [SerializeField, Min(1f)] private float parpadeosPorSegundo = 6f;

    private Collider2D colision;
    private SpriteRenderer[] sprites;

    private void Awake()
    {
        colision = GetComponent<Collider2D>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        float ciclo = tiempoVisible + tiempoOculto;
        // En qué momento del ciclo estamos (de 0 a la duración del ciclo)
        float momento = Mathf.Repeat(Time.timeSinceLevelLoad - desfase, ciclo);

        bool solida = momento < tiempoVisible;
        bool avisando = solida && momento > tiempoVisible - segundosAviso;
        bool seVe = solida && (!avisando || Mathf.Repeat(momento * parpadeosPorSegundo, 1f) < 0.5f);

        // Parpadea, pero sigue siendo sólida hasta que desaparece del todo
        colision.enabled = solida;
        foreach (SpriteRenderer s in sprites)
            s.enabled = seVe;
    }
}
