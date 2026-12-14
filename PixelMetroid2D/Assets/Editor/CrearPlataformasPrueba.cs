using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Herramienta temporal: monta en la escena abierta una plataforma derrumbable
// y una atravesable de prueba. Menú: Herramientas > Crear plataformas de prueba
public static class CrearPlataformasPrueba
{
    private const string RutaTiles = "Assets/Warped Caves/Artwork/Environment/tileset-sliced.png";

    [MenuItem("Herramientas/Crear plataformas de prueba")]
    private static void Crear()
    {
        if (GameObject.Find("Prueba_Derrumbable") != null || GameObject.Find("Prueba_Atravesable") != null)
        {
            Debug.LogWarning("Las plataformas de prueba ya existen.");
            return;
        }

        var jugador = Object.FindFirstObjectByType<MovimientoJugador>();
        int capaSuelo = LayerMask.NameToLayer("Suelo");
        Physics2D.SyncTransforms();
        RaycastHit2D suelo = Physics2D.Raycast(jugador.transform.position, Vector2.down, 20f, 1 << capaSuelo);
        if (suelo.collider == null) { Debug.LogError("No encuentro suelo bajo el jugador."); return; }

        // Buscar el extremo izquierdo del suelo en el que está el jugador
        float techo = suelo.collider.bounds.max.y;
        float izquierda = suelo.collider.bounds.min.x;
        var trozos = Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None)
            .Where(c => c.gameObject.layer == capaSuelo && Mathf.Abs(c.bounds.max.y - techo) < 0.2f)
            .OrderByDescending(c => c.bounds.min.x);
        foreach (var c in trozos)
            if (c.bounds.min.x < izquierda && c.bounds.max.x >= izquierda - 0.2f)
                izquierda = c.bounds.min.x;

        var sprites = AssetDatabase.LoadAllAssetsAtPath(RutaTiles).OfType<Sprite>().ToDictionary(s => s.name);
        Sprite[] baldosas = { sprites["tileset-sliced_0"], sprites["tileset-sliced_2"], sprites["tileset-sliced_4"] };
        var modelo = suelo.collider.GetComponent<SpriteRenderer>();

        var derrumbable = CrearPlataforma("Prueba_Derrumbable", izquierda + 1.5f, techo + 1f,
            baldosas, modelo, new Color(1f, 0.85f, 0.6f), capaSuelo);
        derrumbable.AddComponent<PlataformaDerrumbable>();

        int capaAtravesable = ObtenerCapa("Atravesable");
        var atravesable = CrearPlataforma("Prueba_Atravesable", izquierda + 5.5f, techo + 1f,
            baldosas, modelo, new Color(0.6f, 1f, 1f), capaAtravesable);
        atravesable.GetComponent<BoxCollider2D>().usedByEffector = true;
        var efector = atravesable.AddComponent<PlatformEffector2D>();
        efector.useOneWay = true;
        efector.surfaceArc = 180f;
        efector.useSideFriction = false;
        efector.useSideBounce = false;

        ConfigurarJugador(jugador, capaAtravesable);

        EditorSceneManager.MarkSceneDirty(jugador.gameObject.scene);
        Selection.activeGameObject = derrumbable;
        Debug.Log("Plataformas de prueba creadas junto a " + jugador.name);
    }

    private static GameObject CrearPlataforma(string nombre, float x, float techo, Sprite[] baldosas,
        SpriteRenderer modelo, Color color, int capa)
    {
        float ancho = baldosas[0].bounds.size.x;
        float alto = baldosas[0].bounds.size.y;

        var plataforma = new GameObject(nombre) { layer = capa };
        Undo.RegisterCreatedObjectUndo(plataforma, "Crear " + nombre);
        plataforma.transform.position = new Vector3(x, techo - alto / 2f, 0f);

        for (int i = 0; i < baldosas.Length; i++)
        {
            var hijo = new GameObject("Baldosa" + i) { layer = capa };
            hijo.transform.SetParent(plataforma.transform, false);
            hijo.transform.localPosition = new Vector3((i - 1) * ancho, 0f, 0f);
            var render = hijo.AddComponent<SpriteRenderer>();
            render.sprite = baldosas[i];
            render.color = color;
            if (modelo != null)
            {
                render.sharedMaterial = modelo.sharedMaterial;
                render.sortingLayerID = modelo.sortingLayerID;
                render.sortingOrder = modelo.sortingOrder;
            }
        }

        var caja = plataforma.AddComponent<BoxCollider2D>();
        caja.size = new Vector2(ancho * baldosas.Length, alto);
        return plataforma;
    }

    private static void ConfigurarJugador(MovimientoJugador jugador, int capaAtravesable)
    {
        var bajar = jugador.GetComponent<BajarPlataformaAtravesable>();
        if (bajar == null) bajar = Undo.AddComponent<BajarPlataformaAtravesable>(jugador.gameObject);

        var origen = new SerializedObject(jugador);
        var destino = new SerializedObject(bajar);
        foreach (string campo in new[] { "accionMover", "accionSaltar" })
            destino.FindProperty(campo).objectReferenceValue = origen.FindProperty(campo).objectReferenceValue;
        destino.FindProperty("capaAtravesable").intValue = 1 << capaAtravesable;
        destino.ApplyModifiedProperties();

        origen.FindProperty("capaSuelo").intValue |= 1 << capaAtravesable;
        origen.ApplyModifiedProperties();
    }

    private static int ObtenerCapa(string nombre)
    {
        int existente = LayerMask.NameToLayer(nombre);
        if (existente >= 0) return existente;

        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var capas = tags.FindProperty("layers");
        for (int i = 8; i < capas.arraySize; i++)
        {
            var capa = capas.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(capa.stringValue)) continue;
            capa.stringValue = nombre;
            tags.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            return i;
        }
        throw new System.InvalidOperationException("No quedan capas libres.");
    }
}
