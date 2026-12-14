using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Herramienta de editor: copia Nivel1 a Nivel1_Mapa y pinta en ella la zona Inicio.
// La escena Nivel1 original no se modifica. Menú: Herramientas > Construir zona Inicio
public static class ConstruirZonaInicio
{
    private const string Origen = "Assets/Scenes/Nivel1.unity";
    private const string Destino = "Assets/Scenes/Nivel1_Mapa.unity";

    private static Tilemap fondo, suelo, atravesables, decoracion;

    [MenuItem("Herramientas/Construir zona Inicio")]
    private static void Construir()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Destino) == null)
            AssetDatabase.CopyAsset(Origen, Destino);
        Scene escena = EditorSceneManager.OpenScene(Destino);

        // Ojo: se repinta "Mapa" desde cero, así que se pierden los retoques hechos dentro de él
        foreach (GameObject raiz in escena.GetRootGameObjects())
            if (raiz.name == "Mapa") Object.DestroyImmediate(raiz);

        var jugador = Object.FindFirstObjectByType<MovimientoJugador>();
        Vector3 inicio = jugador.transform.position;

        // La altura del suelo actual bajo el jugador, para que no empiece flotando ni enterrado
        foreach (GameObject raiz in escena.GetRootGameObjects())
            if (raiz.name == "Grid" || raiz.name == "Suelo") raiz.SetActive(true);
        Physics2D.SyncTransforms();
        RaycastHit2D golpe = Physics2D.Raycast(inicio, Vector2.down, 20f, 1 << LayerMask.NameToLayer("Suelo"));
        float alturaSuelo = golpe.collider != null ? golpe.point.y : inicio.y - 1.5f;

        ApagarEscenarioAntiguo(escena);

        var rejilla = new GameObject("Mapa", typeof(Grid));
        rejilla.transform.position = new Vector3(Mathf.Round(inicio.x), alturaSuelo, 0f);

        fondo = CrearTilemap(rejilla, "Fondo", -5, new Color(0.45f, 0.4f, 0.6f));
        suelo = CrearTilemap(rejilla, "Suelo", 0, Color.white);
        atravesables = CrearTilemap(rejilla, "Atravesables", 0, new Color(0.65f, 1f, 1f));
        decoracion = CrearTilemap(rejilla, "Decoracion", -1, Color.white);

        PintarInicio();

        Solidificar(suelo, LayerMask.NameToLayer("Suelo"), false);
        Solidificar(atravesables, LayerMask.NameToLayer("Atravesable"), true);

        CrearPuertaSalida(rejilla.transform);

        // Salto más alto (unas 2,6 casillas) para poder separar las plataformas
        var datosJugador = new SerializedObject(jugador);
        datosJugador.FindProperty("fuerzaImpulso").floatValue = 7.2f;
        datosJugador.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Zona Inicio construida en " + Destino);
    }

    // Se desactivan (no se borran) las plataformas, enemigos y objetos del nivel anterior
    private static void ApagarEscenarioAntiguo(Scene escena)
    {
        string[] apagar = { "CangrejoSaltarin", "CangrejoPatrullador", "Suelo", "RecorridoPlataforma",
            "Grid", "Coleccionables", "Prueba_Derrumbable", "Prueba_Atravesable" };
        foreach (GameObject raiz in escena.GetRootGameObjects())
            if (apagar.Contains(raiz.name)) raiz.SetActive(false);
    }

    private static void PintarInicio()
    {
        // Suelo de roca, con la boca de la cueva (de momento, un hoyo poco profundo)
        for (int x = -13; x <= 19; x++)
        {
            bool boca = x >= -5 && x <= -3;
            if (!boca) Poner(suelo, x, -1, x % 2 == 0 ? 57 : 58);
            Poner(suelo, x, -2, boca ? 57 : 65);
            Poner(suelo, x, -3, x % 3 == 0 ? 80 : 66);
            Poner(suelo, x, -4, 81);
        }
        for (int x = -5; x <= -3; x++) Poner(atravesables, x, -1, x == -4 ? 2 : 1);

        // Paredes laterales y techo con estalactitas
        for (int y = 0; y <= 13; y++)
        {
            Poner(suelo, -14, y, 65);
            Poner(suelo, -13, y, y % 2 == 0 ? 67 : 82);
            Poner(suelo, 19, y, y % 2 == 0 ? 64 : 79);
            Poner(suelo, 20, y, 66);
        }
        for (int x = -12; x <= 18; x++)
        {
            Poner(suelo, x, 13, 81);
            Poner(suelo, x, 12, 93 + ((x + 12) % 4));
            if ((x + 12) % 4 == 1) Poner(decoracion, x, 11, 100);
        }

        // Hueco oscuro detrás de la puerta de salida
        for (int x = -12; x <= -6; x++)
            for (int y = 0; y <= 11; y++) Poner(fondo, x, y, 81);

        // Subida en diagonal: cada plataforma 2 casillas más alta y con 2 de separación
        Plataforma(atravesables, 1, 1);
        Plataforma(atravesables, 6, 3);
        Plataforma(atravesables, 11, 5);

        // Mirador: saliente sin salida con reja
        for (int x = 15; x <= 18; x++) Poner(suelo, x, 7, x == 15 ? 0 : x % 2 == 0 ? 2 : 1);
        Poner(suelo, 18, 8, 6);
        Poner(suelo, 18, 9, 6);
        Poner(suelo, 18, 10, 6);

        // Decoración: setas brillantes, enredaderas y cabeza de piedra
        Poner(decoracion, -12, 0, 49); Poner(decoracion, -12, 1, 37);
        Poner(decoracion, 0, 0, 40);
        Poner(decoracion, 2, 0, 41);
        Poner(decoracion, 16, 0, 50); Poner(decoracion, 17, 0, 51);
        Poner(decoracion, 16, 1, 38); Poner(decoracion, 17, 1, 39);
        Poner(decoracion, 16, 8, 53);
        foreach (int x in new[] { -2, 9 })
        {
            Poner(decoracion, x, 11, 17); Poner(decoracion, x, 10, 30);
        }
        Poner(fondo, -10, 6, 13); Poner(fondo, -9, 6, 14);
        Poner(fondo, -10, 5, 26); Poner(fondo, -9, 5, 27);
    }

    private static void Plataforma(Tilemap mapa, int x, int y)
    {
        Poner(mapa, x, y, 1);
        Poner(mapa, x + 1, y, 2);
        Poner(mapa, x + 2, y, 3);
    }

    private static void CrearPuertaSalida(Transform padre)
    {
        var sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Warped Caves/Artwork/Environment/Props/gate-01.png")
            .OfType<Sprite>().First();
        var puerta = CrearSprite("PuertaSalida", padre, sprite, -3, new Color(0.55f, 0.55f, 0.65f));
        puerta.transform.localPosition = new Vector3(-8.5f, 0f, 0f);
        Bounds b = sprite.bounds;
        float escala = sprite.pixelsPerUnit / 16f;
        puerta.transform.localScale = Vector3.one * escala;
        puerta.transform.localPosition -= new Vector3(0f, b.min.y * escala, 0f);

        // Dos luces apagadas (una por sistema). Cada orbe son dos medias baldosas
        var mitadIzquierda = AssetDatabase.LoadAssetAtPath<Tile>("Assets/Palettes/tileset-sliced_7.asset").sprite;
        var mitadDerecha = AssetDatabase.LoadAssetAtPath<Tile>("Assets/Palettes/tileset-sliced_12.asset").sprite;
        string[] nombres = { "Luz_Cueva", "Luz_Ruinas" };
        Color apagada = new Color(0.3f, 0.3f, 0.35f);
        for (int i = 0; i < 2; i++)
        {
            var luz = new GameObject(nombres[i]);
            luz.transform.SetParent(padre, false);
            luz.transform.localPosition = new Vector3(i == 0 ? -9.5f : -7.5f, 3.8f, 0f);
            CrearSprite("Izquierda", luz.transform, mitadIzquierda, -2, apagada).transform.localPosition = new Vector3(-0.5f, 0f, 0f);
            CrearSprite("Derecha", luz.transform, mitadDerecha, -2, apagada).transform.localPosition = new Vector3(0.5f, 0f, 0f);
        }
    }

    private static GameObject CrearSprite(string nombre, Transform padre, Sprite sprite, int orden, Color color)
    {
        var objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        var render = objeto.AddComponent<SpriteRenderer>();
        render.sprite = sprite;
        render.color = color;
        render.sortingOrder = orden;
        return objeto;
    }

    private static Tilemap CrearTilemap(GameObject rejilla, string nombre, int orden, Color color)
    {
        var objeto = new GameObject(nombre, typeof(Tilemap), typeof(TilemapRenderer));
        objeto.transform.SetParent(rejilla.transform, false);
        objeto.GetComponent<TilemapRenderer>().sortingOrder = orden;
        var mapa = objeto.GetComponent<Tilemap>();
        mapa.color = color;
        return mapa;
    }

    private static void Poner(Tilemap mapa, int x, int y, int numero)
    {
        var baldosa = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Palettes/tileset-sliced_" + numero + ".asset");
        var celda = new Vector3Int(x, y, 0);
        mapa.SetTile(celda, baldosa);
        // Colisión cuadrada: así no quedan huecos raros entre baldosas
        mapa.SetColliderType(celda, Tile.ColliderType.Grid);
    }

    // Añade colisión a un tilemap, uniendo las baldosas en una sola forma
    private static void Solidificar(Tilemap mapa, int capa, bool atravesable)
    {
        GameObject objeto = mapa.gameObject;
        objeto.layer = capa;
        var cuerpo = objeto.AddComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Static;
        var compuesto = objeto.AddComponent<CompositeCollider2D>();
        compuesto.geometryType = CompositeCollider2D.GeometryType.Polygons;
        var colision = objeto.AddComponent<TilemapCollider2D>();
        colision.compositeOperation = Collider2D.CompositeOperation.Merge;

        if (!atravesable) return;
        compuesto.usedByEffector = true;
        var efector = objeto.AddComponent<PlatformEffector2D>();
        efector.useOneWay = true;
        efector.surfaceArc = 160f;
        efector.useSideFriction = false;
        efector.useSideBounce = false;
    }
}
