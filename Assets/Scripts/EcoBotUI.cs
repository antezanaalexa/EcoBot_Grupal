using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.EventSystems;

public class EcoBotUI : MonoBehaviour
{
    // ---------- Paleta (Marrón oscuro, bordes amarillos, texto blanco/negro) ----------
    static readonly Color cPanel = new Color(0.16f, 0.11f, 0.08f, 0.94f); // Marrón oscuro principal
    static readonly Color cPanel2 = new Color(0.24f, 0.17f, 0.12f, 1f);    // Marrón medio (slots)
    static readonly Color cBorde = new Color(0.96f, 0.78f, 0.22f, 1f);    // Amarillo cálido para trazos
    static readonly Color cAcento = new Color(0.95f, 0.74f, 0.18f, 1f);    // Amarillo dorado (fondo claro -> texto negro)
    static readonly Color cTexto = new Color(0.98f, 0.96f, 0.92f, 1f);    // Blanco cálido (para fondos oscuros)
    static readonly Color cTextoOscuro = new Color(0.10f, 0.07f, 0.05f, 1f);    // Negro/marrón profundo (para fondos claros)
    static readonly Color cTenue = new Color(0.84f, 0.77f, 0.66f, 1f);    // Crema suave (etiquetas)
    static readonly Color cRojo = new Color(0.92f, 0.26f, 0.26f, 1f);
    static readonly Color cAmbar = new Color(0.98f, 0.68f, 0.18f, 1f);
    static readonly Color cOro = new Color(1.00f, 0.82f, 0.20f, 1f);
    static readonly Color cVacio = new Color(0.28f, 0.20f, 0.15f, 1f);
    static readonly Color cBoton = new Color(0.32f, 0.22f, 0.16f, 1f);    // Botón marrón oscuro (texto blanco)
    static readonly Color cFondo = new Color(0.11f, 0.08f, 0.06f, 1f);    // Fondo menú marrón profundo

    // ---------- Anclas ----------
    static readonly Vector2 centro = new Vector2(.5f, .5f);
    static readonly Vector2 arrIzq = new Vector2(0, 1);
    static readonly Vector2 arrDer = new Vector2(1, 1);
    static readonly Vector2 arrCen = new Vector2(.5f, 1);
    static readonly Vector2 abaCen = new Vector2(.5f, 0);
    static readonly Vector2 abaIzq = new Vector2(0, 0);
    static readonly Vector2 cenIzq = new Vector2(0, .5f);

    // ---------- Sprites dibujados por código ----------
    static Sprite spriteGrande, spritePildora, spriteCorazon, spriteEstrella, spriteFlecha;
    static float[] estX, estY;

    class SlotUI { public Image fondo, chip; public TextMeshProUGUI nombre, categoria; }
    class GuiaUI { public RectTransform panel, flecha; public Image flechaImg; public TextMeshProUGUI titulo, detalle; }

    GameManager gm;
    MenuManager menu;
    RectTransform raiz, ventana, pausa, resultado;
    EcoBotInventario inventario;
    RenderTexture retratoRender;
    float ocultarAviso;

    // HUD
    Image[] corazones;
    TextMeshProUGUI puntos, tiempo, progreso, mochilaConteo, aviso, txtInteraccion;
    RectTransform barraTiempo, barraProgreso, avisoPanel, panelInteraccion;
    Image barraTiempoImg;
    SlotUI[] slots;

    // Guía de flechas
    GuiaUI guiaBasura, guiaTacho;
    BasuraItem[] basuras;
    CanecaReciclaje[] tachos;
    Transform marcadores;
    bool guiaActiva = true;

    // Menú
    Image[] botonesNivel;
    TextMeshProUGUI txtDescripcion;

    // =====================================================================
    //  Sprites
    // =====================================================================
    static void PrepararSprites()
    {
        if (spriteGrande != null) return;
        spriteGrande = Redondeado(64, 16);
        spritePildora = Redondeado(32, 14);
        spriteCorazon = Forma(64, EnCorazon);
        spriteEstrella = Forma(64, EnEstrella);
        spriteFlecha = Forma(64, EnFlecha);
    }
    static Sprite Redondeado(int tam, int radio)
    {
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
        Color32[] px = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
            for (int x = 0; x < tam; x++)
            {
                float cx = Mathf.Clamp(x + .5f, radio, tam - radio), cy = Mathf.Clamp(y + .5f, radio, tam - radio);
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(cx, cy));
                px[y * tam + x] = new Color(1, 1, 1, Mathf.Clamp01(radio - d + .5f));
            }
        tex.SetPixels32(px); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radio, radio, radio, radio));
    }
    static Sprite Forma(int tam, System.Func<float, float, bool> dentro)
    {
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
        Color32[] px = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
            for (int x = 0; x < tam; x++)
            {
                int cuenta = 0;
                for (int sy = 0; sy < 3; sy++)
                    for (int sx = 0; sx < 3; sx++)
                    {
                        float u = ((x + (sx + .5f) / 3f) / tam) * 2f - 1f;
                        float v = ((y + (sy + .5f) / 3f) / tam) * 2f - 1f;
                        if (dentro(u, v)) cuenta++;
                    }
                px[y * tam + x] = new Color(1, 1, 1, cuenta / 9f);
            }
        tex.SetPixels32(px); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(.5f, .5f), tam);
    }
    static bool EnCorazon(float u, float v)
    {
        float X = u * 1.3f, Y = v * 1.3f + .12f;
        float a = X * X + Y * Y - 1f;
        return a * a * a - X * X * Y * Y * Y <= 0f;
    }
    static bool EnFlecha(float u, float v)
    {
        if (v >= .05f && v <= .95f) return Mathf.Abs(u) <= (.95f - v) / .9f * .75f;
        return v >= -.9f && v < .05f && Mathf.Abs(u) <= .22f;
    }
    static bool EnEstrella(float u, float v)
    {
        if (estX == null)
        {
            estX = new float[10]; estY = new float[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = Mathf.PI / 2f + i * Mathf.PI / 5f, r = i % 2 == 0 ? .95f : .4f;
                estX[i] = Mathf.Cos(ang) * r; estY[i] = Mathf.Sin(ang) * r;
            }
        }
        bool dentro = false;
        for (int i = 0, j = 9; i < 10; j = i++)
            if ((estY[i] > v) != (estY[j] > v) && u < (estX[j] - estX[i]) * (v - estY[i]) / (estY[j] - estY[i]) + estX[i]) dentro = !dentro;
        return dentro;
    }

    // =====================================================================
    //  Herramientas para construir la interfaz (con borde amarillo)
    // =====================================================================
    void PrepararCanvas()
    {
        PrepararSprites();
        foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) canvas.gameObject.SetActive(false);
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var eventos = new GameObject("EventSystem", typeof(EventSystem));
            eventos.AddComponent<StandaloneInputModule>();
        }
        GameObject obj = new GameObject("EcoBot UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = obj.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 100;
        var esc = obj.GetComponent<CanvasScaler>(); esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        esc.referenceResolution = new Vector2(1280, 720); esc.matchWidthOrHeight = .5f;
        raiz = obj.GetComponent<RectTransform>();
    }
    RectTransform Nodo(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
    {
        var obj = new GameObject(nombre, typeof(RectTransform)); obj.transform.SetParent(padre, false);
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = ancla; r.pivot = ancla; r.anchoredPosition = pos; r.sizeDelta = tam;
        return r;
    }
    // Agrega borde amarillo automático a los paneles principales
    RectTransform Caja(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, Color color, Sprite sprite = null, bool cortado = true, bool conBorde = false)
    {
        var r = Nodo(nombre, padre, ancla, pos, tam);
        var img = r.gameObject.AddComponent<Image>(); img.color = color; img.raycastTarget = false;
        if (sprite != null) { img.sprite = sprite; img.type = cortado ? Image.Type.Sliced : Image.Type.Simple; }
        if (conBorde)
        {
            var borde = r.gameObject.AddComponent<Outline>();
            borde.effectColor = cBorde;
            borde.effectDistance = new Vector2(2.2f, -2.2f);
        }
        return r;
    }
    RectTransform Relleno(string nombre, Transform padre, Color color, bool bloquear)
    {
        var obj = new GameObject(nombre, typeof(RectTransform), typeof(Image)); obj.transform.SetParent(padre, false);
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        var img = obj.GetComponent<Image>(); img.color = color; img.raycastTarget = bloquear;
        return r;
    }
    TextMeshProUGUI Texto(string contenido, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, int tamLetra = 22,
                          Color? color = null, TextAlignmentOptions alineacion = TextAlignmentOptions.Center, bool negrita = false)
    {
        var r = Nodo("Texto", padre, ancla, pos, tam);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = contenido; t.fontSize = tamLetra; t.color = color.HasValue ? color.Value : cTexto;
        t.alignment = alineacion; t.raycastTarget = false;
        t.margin = new Vector4(4, 2, 4, 2); // Margen interno extra para que no toque bordes
        if (negrita) t.fontStyle = FontStyles.Bold;
        return t;
    }
    // Detecta automáticamente si el botón tiene fondo claro para poner texto negro, o fondo oscuro para texto blanco
    static Color TextoContrastado(Color fondo)
    {
        float luminancia = 0.299f * fondo.r + 0.587f * fondo.g + 0.114f * fondo.b;
        return luminancia > 0.55f ? cTextoOscuro : cTexto;
    }
    RectTransform Boton(string titulo, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, Color color, UnityAction accion, int tamLetra = 21)
    {
        var r = Caja(titulo, padre, ancla, pos, tam, color, spriteGrande, true, true);
        var img = r.GetComponent<Image>(); img.raycastTarget = true;
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = img;
        ColorBlock c = b.colors;
        c.normalColor = new Color(.94f, .94f, .94f); c.highlightedColor = Color.white;
        c.pressedColor = new Color(.75f, .75f, .75f); c.selectedColor = new Color(.94f, .94f, .94f); c.fadeDuration = .08f;
        b.colors = c;
        b.onClick.AddListener(() => EcoBotAudio.Sonar(520)); b.onClick.AddListener(accion);
        Texto(titulo, r, centro, Vector2.zero, tam, tamLetra, TextoContrastado(color), TextAlignmentOptions.Center, true);
        return r;
    }
    static Color ColorResiduo(string tipo)
    {
        switch ((tipo ?? "").Trim().ToLowerInvariant())
        {
            case "plastico": case "plástico": return new Color(.95f, .76f, .2f);
            case "papel": return new Color(.35f, .62f, .95f);
            case "vidrio": return new Color(.3f, .85f, .6f);
            case "organico": case "orgánico": return new Color(.85f, .52f, .3f);
            case "metal": return new Color(.75f, .80f, .86f);
            default: return cTenue;
        }
    }

    // =====================================================================
    //  Menú principal (con márgenes amplios)
    // =====================================================================
    public void CrearMenu(MenuManager controlador)
    {
        menu = controlador; PrepararCanvas();
        Relleno("Fondo", raiz, cFondo, false);
        var tarjeta = Caja("Menu", raiz, centro, new Vector2(-300, 0), new Vector2(540, 640), cPanel, spriteGrande, true, true);
        Texto("ECOBOT", tarjeta, arrCen, new Vector2(0, -28), new Vector2(490, 84), 70, cAcento, TextAlignmentOptions.Center, true);
        Texto("Un pequeño robot. Un parque por recuperar.", tarjeta, arrCen, new Vector2(0, -114), new Vector2(490, 32), 19, cTenue);
        Texto("DIFICULTAD", tarjeta, arrCen, new Vector2(0, -162), new Vector2(490, 24), 14, cTenue, TextAlignmentOptions.Center, true);
        botonesNivel = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            NivelDificultad nivel = (NivelDificultad)i;
            RectTransform b = Boton(Dificultad.NombreDe(nivel), tarjeta, arrCen, new Vector2(-162 + i * 162, -190), new Vector2(152, 46),
                                    Dificultad.ColorDe(nivel), () => { Dificultad.Actual = nivel; ActualizarDificultadMenu(); }, 16);
            botonesNivel[i] = b.GetComponent<Image>();
        }
        txtDescripcion = Texto("", tarjeta, arrCen, new Vector2(0, -246), new Vector2(480, 48), 16, cTenue);
        Boton("JUGAR", tarjeta, arrCen, new Vector2(0, -308), new Vector2(476, 58), cAcento, menu.CargarJuego, 26);
        Boton("INSTRUCCIONES", tarjeta, arrCen, new Vector2(0, -378), new Vector2(476, 48), cBoton, MostrarInstrucciones, 19);
        Boton("AUDIO", tarjeta, arrCen, new Vector2(0, -436), new Vector2(476, 48), cBoton, MostrarOpciones, 19);
        Boton("CRÉDITOS", tarjeta, arrCen, new Vector2(0, -494), new Vector2(476, 48), cBoton, MostrarCreditos, 19);
        Boton("SALIR", tarjeta, arrCen, new Vector2(0, -552), new Vector2(476, 48), cBoton, menu.SalirDelJuego, 19);
        ActualizarDificultadMenu();
        CrearRetrato();
    }
    void ActualizarDificultadMenu()
    {
        if (botonesNivel == null) return;
        for (int i = 0; i < 3; i++)
            botonesNivel[i].color = i == (int)Dificultad.Actual ? Dificultad.ColorDe((NivelDificultad)i) : cVacio;
        if (txtDescripcion != null) txtDescripcion.text = Dificultad.Resumen;
    }
    void CrearRetrato()
    {
        var modelo = new GameObject("EcoBot vista previa"); modelo.transform.position = new Vector3(0, 0, 0);
        modelo.AddComponent<RobotRojo>(); modelo.layer = 30;
        var camObj = new GameObject("Camara retrato"); var cam = camObj.AddComponent<Camera>();
        camObj.transform.position = new Vector3(0, 1.1f, 4.2f); camObj.transform.LookAt(new Vector3(0, 1.05f, 0));
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = cFondo;
        cam.cullingMask = 1 << 30; cam.fieldOfView = 36;
        RenderTexture render = new RenderTexture(640, 640, 16); retratoRender = render; cam.targetTexture = render;
        var retrato = new GameObject("Retrato", typeof(RectTransform), typeof(RawImage));
        retrato.transform.SetParent(raiz, false); var panel = retrato.GetComponent<RectTransform>();
        panel.anchorMin = panel.anchorMax = centro; panel.anchoredPosition = new Vector2(320, 30); panel.sizeDelta = new Vector2(500, 500);
        var imagen = retrato.GetComponent<RawImage>(); imagen.texture = render; imagen.raycastTarget = false;
        var luz = new GameObject("Luz retrato"); var l = luz.AddComponent<Light>(); l.type = LightType.Directional;
        l.intensity = 1.4f; l.cullingMask = 1 << 30; luz.transform.rotation = Quaternion.Euler(35, -25, 0);
        Texto("Tu misión: devolverle la vida al parque", raiz, centro, new Vector2(320, -250), new Vector2(520, 50), 23, cTexto, TextAlignmentOptions.Center, true);
    }

    // =====================================================================
    //  HUD de la partida (Cajas marrón oscuro, borde amarillo y márgenes holgados)
    // =====================================================================
    public void CrearJuego(GameManager controlador)
    {
        gm = controlador; inventario = FindFirstObjectByType<EcoBotInventario>(); PrepararCanvas();

        // --- Vidas (arriba a la izquierda) ---
        var pv = Caja("Vidas", raiz, arrIzq, new Vector2(24, -24), new Vector2(316, 86), cPanel, spriteGrande, true, true);
        Texto("VIDAS", pv, arrIzq, new Vector2(22, -12), new Vector2(140, 22), 14, cTenue, TextAlignmentOptions.Left, true);
        corazones = new Image[gm.vidasMaximas];
        for (int i = 0; i < corazones.Length; i++)
            corazones[i] = Caja("Corazon", pv, arrIzq, new Vector2(22 + i * 44, -38), new Vector2(34, 34), cRojo, spriteCorazon, false).GetComponent<Image>();

        // Píldora de nivel (con texto contrastado blanco o negro según el color de dificultad)
        Color colNivel = Dificultad.ColorNivel;
        var nivel = Caja("Nivel", raiz, arrIzq, new Vector2(24, -120), new Vector2(180, 34), colNivel, spritePildora, true, true);
        Texto("NIVEL " + Dificultad.Nombre, nivel, centro, Vector2.zero, new Vector2(170, 32), 14, TextoContrastado(colNivel), TextAlignmentOptions.Center, true);

        // --- Puntos y tiempo (arriba a la derecha, alineado a 320px con las guías) ---
        var pm = Caja("Marcadores", raiz, arrDer, new Vector2(-24, -24), new Vector2(320, 96), cPanel, spriteGrande, true, true);
        Texto("PUNTOS", pm, arrIzq, new Vector2(20, -12), new Vector2(130, 22), 14, cTenue, TextAlignmentOptions.Left, true);
        puntos = Texto("0", pm, arrIzq, new Vector2(20, -34), new Vector2(140, 38), 28, cTexto, TextAlignmentOptions.Left, true);
        Texto("TIEMPO", pm, arrIzq, new Vector2(174, -12), new Vector2(126, 22), 14, cTenue, TextAlignmentOptions.Left, true);
        tiempo = Texto("00:00", pm, arrIzq, new Vector2(174, -34), new Vector2(126, 38), 28, cTexto, TextAlignmentOptions.Left, true);
        var fondoTiempo = Caja("BarraTiempo", pm, abaIzq, new Vector2(20, 14), new Vector2(280, 10), cVacio, spritePildora);
        barraTiempo = CrearRelleno(fondoTiempo, cAcento); barraTiempoImg = barraTiempo.GetComponent<Image>();

        // --- Progreso de limpieza (arriba al centro, ajustado para dejar aire a los lados) ---
        var pp = Caja("Progreso", raiz, arrCen, new Vector2(0, -24), new Vector2(490, 80), cPanel, spriteGrande, true, true);
        Texto("LIMPIEZA DEL PARQUE", pp, arrIzq, new Vector2(22, -12), new Vector2(290, 24), 14, cTenue, TextAlignmentOptions.Left, true);
        progreso = Texto("0 / 0", pp, arrDer, new Vector2(-22, -10), new Vector2(150, 28), 21, cTexto, TextAlignmentOptions.Right, true);
        var fondoProgreso = Caja("BarraProgreso", pp, abaIzq, new Vector2(22, 16), new Vector2(446, 14), cVacio, spritePildora);
        barraProgreso = CrearRelleno(fondoProgreso, cAcento);

        // --- Avisos (debajo del progreso) ---
        avisoPanel = Caja("Aviso", raiz, arrCen, new Vector2(0, -116), new Vector2(490, 58), cPanel, spriteGrande, true, true);
        aviso = Texto("", avisoPanel, centro, Vector2.zero, new Vector2(454, 48), 18, cTexto, TextAlignmentOptions.Center, true);
        avisoPanel.gameObject.SetActive(false);

        // --- Indicación de la tecla E (fondo claro con letra negra) ---
        panelInteraccion = Caja("Interaccion", raiz, abaCen, new Vector2(0, 168), new Vector2(430, 58), cPanel, spriteGrande, true, true);
        var tecla = Caja("Tecla", panelInteraccion, cenIzq, new Vector2(14, 0), new Vector2(38, 38), cTexto, spriteGrande);
        Texto("E", tecla, centro, Vector2.zero, new Vector2(38, 38), 22, cTextoOscuro, TextAlignmentOptions.Center, true);
        txtInteraccion = Texto("", panelInteraccion, cenIzq, new Vector2(64, 0), new Vector2(350, 42), 19, cTexto, TextAlignmentOptions.Left, true);
        panelInteraccion.gameObject.SetActive(false);

        // --- Mochila (abajo al centro con más aire entre bordes y slots) ---
        int n = inventario != null ? inventario.limiteInventario : 3;
        float ancho = n * 212 + 28;
        var pmoch = Caja("Mochila", raiz, abaCen, new Vector2(0, 32), new Vector2(ancho, 118), cPanel, spriteGrande, true, true);
        Texto("MOCHILA", pmoch, arrIzq, new Vector2(22, -10), new Vector2(160, 22), 14, cTenue, TextAlignmentOptions.Left, true);
        mochilaConteo = Texto("", pmoch, arrDer, new Vector2(-22, -10), new Vector2(110, 22), 14, cTenue, TextAlignmentOptions.Right, true);
        slots = new SlotUI[n];
        for (int i = 0; i < n; i++)
        {
            var s = new SlotUI();
            var fondo = Caja("Slot", pmoch, arrIzq, new Vector2(20 + i * 212, -38), new Vector2(200, 68), cVacio, spriteGrande, true, true);
            s.fondo = fondo.GetComponent<Image>();
            s.chip = Caja("Color", fondo, cenIzq, new Vector2(12, 0), new Vector2(8, 42), cVacio, spritePildora).GetComponent<Image>();
            s.nombre = Texto("", fondo, arrIzq, new Vector2(30, -11), new Vector2(160, 24), 15, cTexto, TextAlignmentOptions.Left, true);
            s.nombre.overflowMode = TextOverflowModes.Ellipsis;
            s.categoria = Texto("", fondo, arrIzq, new Vector2(30, -37), new Vector2(160, 20), 13, cTenue, TextAlignmentOptions.Left, true);
            slots[i] = s;
        }
        var barraControles = Caja("Controles", raiz, abaCen, new Vector2(0, 4), new Vector2(820, 24), new Color(0.10f, 0.07f, 0.05f, 0.78f), spritePildora);
        Texto("WASD mover   ·   Shift correr   ·   Espacio saltar   ·   E interactuar   ·   G guía   ·   Esc pausa", barraControles, centro, Vector2.zero, new Vector2(800, 22), 13, cTenue);

        // --- Guía: flechas hacia la basura y los tachos ---
        basuras = FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
        tachos = FindObjectsByType<CanecaReciclaje>(FindObjectsSortMode.None);
        marcadores = new GameObject("Guia marcadores").transform;
        foreach (BasuraItem b in basuras) MarcadorBasura.Crear(b, ColorResiduo(b.tipoResiduo), marcadores);
        guiaBasura = CrearGuia(new Vector2(-24, -134));
        guiaTacho = CrearGuia(new Vector2(-24, -224));

        // --- Pausa ---
        pausa = Relleno("Pausa", raiz, new Color(0, 0, 0, .65f), true);
        var pp2 = Caja("Panel", pausa, centro, Vector2.zero, new Vector2(450, 460), cPanel, spriteGrande, true, true);
        Texto("PAUSA", pp2, arrCen, new Vector2(0, -26), new Vector2(400, 60), 42, cAcento, TextAlignmentOptions.Center, true);
        Boton("CONTINUAR", pp2, arrCen, new Vector2(0, -108), new Vector2(360, 50), cAcento, gm.CambiarPausa);
        Boton("REINICIAR", pp2, arrCen, new Vector2(0, -168), new Vector2(360, 50), cBoton, gm.Reintentar);
        Boton("AUDIO", pp2, arrCen, new Vector2(0, -228), new Vector2(360, 50), cBoton, MostrarOpciones);
        Boton("INSTRUCCIONES", pp2, arrCen, new Vector2(0, -288), new Vector2(360, 50), cBoton, MostrarInstrucciones);
        Boton("MENÚ PRINCIPAL", pp2, arrCen, new Vector2(0, -348), new Vector2(360, 50), cBoton, gm.IrAlMenuPrincipal);
        pausa.gameObject.SetActive(false);
    }
    GuiaUI CrearGuia(Vector2 pos)
    {
        var g = new GuiaUI();
        g.panel = Caja("Guia", raiz, arrDer, pos, new Vector2(320, 80), cPanel, spriteGrande, true, true);
        g.flecha = Caja("Flecha", g.panel, cenIzq, new Vector2(42, 0), new Vector2(44, 44), cAmbar, spriteFlecha, false);
        g.flecha.pivot = new Vector2(.5f, .5f);
        g.flechaImg = g.flecha.GetComponent<Image>();
        g.titulo = Texto("", g.panel, arrIzq, new Vector2(76, -12), new Vector2(232, 22), 13, cTenue, TextAlignmentOptions.Left, true);
        g.detalle = Texto("", g.panel, arrIzq, new Vector2(76, -37), new Vector2(232, 30), 17, cTexto, TextAlignmentOptions.Left, true);
        g.detalle.overflowMode = TextOverflowModes.Ellipsis;
        g.panel.gameObject.SetActive(false);
        return g;
    }
    void MostrarGuia(GuiaUI g, string titulo, string nombre, Vector3 destino, Color color, Transform jugador, Vector3 adelante)
    {
        Vector3 dir = destino - jugador.position; dir.y = 0;
        float angulo = Vector3.SignedAngle(adelante, dir, Vector3.up);
        g.panel.gameObject.SetActive(true);
        g.flecha.localRotation = Quaternion.Euler(0, 0, -angulo);
        g.flechaImg.color = color;
        g.titulo.text = titulo;
        g.detalle.text = nombre + " · " + (dir.magnitude < 3f ? "¡aquí cerca!" : Mathf.RoundToInt(dir.magnitude) + " m");
    }
    void ActualizarGuias()
    {
        if (!guiaActiva || inventario == null || guiaBasura == null)
        {
            if (guiaBasura != null) guiaBasura.panel.gameObject.SetActive(false);
            if (guiaTacho != null) guiaTacho.panel.gameObject.SetActive(false);
            return;
        }
        Transform jugador = inventario.transform;
        Camera cam = Camera.main;
        Vector3 adelante = cam != null ? cam.transform.forward : jugador.forward;
        adelante.y = 0; if (adelante.sqrMagnitude < .001f) adelante = Vector3.forward;
        int llevados = inventario.listaInventario.Count;
        bool llena = llevados >= inventario.limiteInventario;

        BasuraItem basura = null; float mejor = float.MaxValue;
        if (!llena)
            foreach (BasuraItem b in basuras)
            {
                if (b == null || !b.gameObject.activeInHierarchy) continue;
                Vector3 d = b.transform.position - jugador.position; d.y = 0;
                if (d.sqrMagnitude < mejor) { mejor = d.sqrMagnitude; basura = b; }
            }
        if (basura != null) MostrarGuia(guiaBasura, "BASURA MÁS CERCANA", basura.nombreItem, basura.transform.position, ColorResiduo(basura.tipoResiduo), jugador, adelante);
        else guiaBasura.panel.gameObject.SetActive(false);

        CanecaReciclaje tacho = null; mejor = float.MaxValue;
        if (llevados > 0)
            foreach (CanecaReciclaje t in tachos)
            {
                if (t == null || !t.gameObject.activeInHierarchy || !inventario.TieneResiduo(t.tipoPermitido)) continue;
                Vector3 d = t.transform.position - jugador.position; d.y = 0;
                if (d.sqrMagnitude < mejor) { mejor = d.sqrMagnitude; tacho = t; }
            }
        if (tacho != null) MostrarGuia(guiaTacho, llena ? "MOCHILA LLENA: VE A UN TACHO" : "TACHO PARA TU RESIDUO", tacho.nombreCaneca, tacho.transform.position, ColorResiduo(tacho.tipoPermitido), jugador, adelante);
        else guiaTacho.panel.gameObject.SetActive(false);
    }
    RectTransform CrearRelleno(RectTransform fondo, Color color)
    {
        var r = Caja("Relleno", fondo, centro, Vector2.zero, Vector2.zero, color, spritePildora);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0, .5f); r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }
    void Update()
    {
        if (gm == null || corazones == null) return;
        if (Input.GetKeyDown(KeyCode.G) && gm.EnJuego)
        {
            guiaActiva = !guiaActiva;
            marcadores.gameObject.SetActive(guiaActiva);
            gm.MostrarAviso("Guía " + (guiaActiva ? "activada" : "desactivada") + " (tecla G)", cTexto);
        }
        ActualizarGuias();
        for (int i = 0; i < corazones.Length; i++) corazones[i].color = i < gm.Vidas ? cRojo : cVacio;
        puntos.text = gm.puntos.ToString();

        int seg = Mathf.CeilToInt(gm.Tiempo);
        tiempo.text = (seg / 60).ToString("00") + ":" + (seg % 60).ToString("00");
        bool urgente = gm.Tiempo < 30f;
        tiempo.color = urgente ? Color.Lerp(cTexto, cRojo, Mathf.PingPong(Time.unscaledTime * 3f, 1f)) : cTexto;
        float fracTiempo = gm.duracionPartida > 0 ? Mathf.Clamp01(gm.Tiempo / gm.duracionPartida) : 0;
        barraTiempo.anchorMax = new Vector2(fracTiempo, 1);
        barraTiempoImg.color = urgente ? cRojo : (fracTiempo < .5f ? cAmbar : cAcento);

        progreso.text = gm.Reciclados + " / " + gm.TotalResiduos;
        barraProgreso.anchorMax = new Vector2(gm.TotalResiduos > 0 ? Mathf.Clamp01((float)gm.Reciclados / gm.TotalResiduos) : 0, 1);

        var inv = inventario;
        if (inv != null) mochilaConteo.text = inv.listaInventario.Count + " / " + inv.limiteInventario;
        for (int i = 0; i < slots.Length; i++)
        {
            var s = slots[i];
            if (inv != null && i < inv.listaInventario.Count)
            {
                ItemResiduo item = inv.listaInventario[i];
                Color c = ColorResiduo(item.tipoCategoria);
                s.fondo.color = Color.Lerp(cPanel2, c, .18f); s.chip.color = c;
                s.nombre.text = item.nombreMostrado; s.nombre.color = cTexto;
                s.categoria.text = item.tipoCategoria.ToUpper(); s.categoria.color = c;
            }
            else
            {
                s.fondo.color = cPanel2; s.chip.color = cVacio;
                s.nombre.text = "Vacío"; s.nombre.color = cTenue; s.categoria.text = "";
            }
        }
        if (avisoPanel.gameObject.activeSelf && Time.unscaledTime > ocultarAviso) avisoPanel.gameObject.SetActive(false);
    }
    void OnDestroy() { if (retratoRender != null) { retratoRender.Release(); Destroy(retratoRender); } }

    public void Aviso(string mensaje, Color color)
    {
        if (avisoPanel == null) return;
        avisoPanel.gameObject.SetActive(true);
        aviso.text = mensaje;
        ocultarAviso = Time.unscaledTime + 3.5f;

        // Detecta si el aviso es de peligro/error (tono rojizo) para pintar la caja roja con texto blanco
        bool esAdvertencia = color.r > 0.7f && color.g < 0.45f;
        var fondoImg = avisoPanel.GetComponent<Image>();

        if (esAdvertencia)
        {
            fondoImg.color = new Color(0.82f, 0.16f, 0.18f, 0.96f); // Fondo rojo intenso
            aviso.color = Color.white;                              // Letras blancas nítidas
        }
        else
        {
            fondoImg.color = cPanel;                                // Fondo marrón habitual
            aviso.color = color;                                    // Color del mensaje normal
        }
    }
    public void IndicarInteraccion(string mensaje)
    {
        if (panelInteraccion == null) return;
        bool hay = !string.IsNullOrEmpty(mensaje);
        if (panelInteraccion.gameObject.activeSelf != hay) panelInteraccion.gameObject.SetActive(hay);
        if (!hay) return;
        if (mensaje.StartsWith("[E] ")) mensaje = mensaje.Substring(4);
        txtInteraccion.text = mensaje;
    }
    public void MostrarPausa(bool activa) { if (!activa) CerrarVentana(); pausa.gameObject.SetActive(activa); }

    // =====================================================================
    //  Resultado y ventanas
    // =====================================================================
    public void MostrarResultado(bool victoria)
    {
        CerrarVentana(); pausa.gameObject.SetActive(false);
        if (panelInteraccion != null) panelInteraccion.gameObject.SetActive(false);
        bool haySiguiente = victoria && Dificultad.Actual != NivelDificultad.Dificil;
        NivelDificultad siguiente = (NivelDificultad)Mathf.Min((int)Dificultad.Actual + 1, 2);

        resultado = Relleno("Resultado", raiz, new Color(0, 0, 0, .65f), true);
        var p = Caja("Panel", resultado, centro, Vector2.zero, new Vector2(660, victoria ? 660 : 600), cPanel, spriteGrande, true, true);
        string titulo = !victoria ? "MISIÓN SIN COMPLETAR" : (haySiguiente ? "¡VICTORIA!" : "¡JUEGO COMPLETADO!");
        Texto(titulo, p, arrCen, new Vector2(0, -28), new Vector2(610, 60), 42,
              victoria ? cAcento : new Color(1f, .5f, .45f), TextAlignmentOptions.Center, true);
        float yTexto = -104;
        if (victoria)
        {
            for (int i = 0; i < 3; i++)
                Caja("Estrella", p, arrCen, new Vector2(-84 + i * 84, -100), new Vector2(64, 64), i < gm.Estrellas ? cOro : cVacio, spriteEstrella, false);
            yTexto = -186;
        }
        string motivo = !victoria ? (gm.Vidas == 0 ? "Te quedaste sin vidas." : "Se terminó el tiempo.")
                      : (haySiguiente ? "¡Parque limpio! ¿Te animas al siguiente nivel?" : "¡Recuperaste el parque en el nivel más difícil!");
        string detalle = "Nivel: " + Dificultad.Nombre + "\nPuntos: " + gm.puntos;
        if (victoria && gm.BonusVictoria > 0) detalle += "  (incluye +" + gm.BonusVictoria + " por tiempo)";
        detalle += "\nReciclados: " + gm.Reciclados + " / " + gm.TotalResiduos;
        if (victoria) detalle += "\nRécord: " + Dificultad.Record + (gm.NuevoRecord ? "  ¡NUEVO RÉCORD!" : "");
        Texto(motivo + "\n\n" + detalle, p, arrCen, new Vector2(0, yTexto), new Vector2(590, 200), 21);

        float y = 36;
        Boton("MENÚ PRINCIPAL", p, abaCen, new Vector2(0, y), new Vector2(360, 50), cBoton, gm.IrAlMenuPrincipal); y += 64;
        Boton(victoria ? "REPETIR NIVEL" : "VOLVER A JUGAR", p, abaCen, new Vector2(0, y), new Vector2(360, 50), haySiguiente ? cBoton : cAcento, gm.Reintentar); y += 64;
        if (haySiguiente)
            Boton("SIGUIENTE NIVEL: " + Dificultad.NombreDe(siguiente), p, abaCen, new Vector2(0, y), new Vector2(440, 54), Dificultad.ColorDe(siguiente), gm.SiguienteNivel, 21);
    }
    RectTransform AbrirVentana(string titulo, float alto = 540)
    {
        CerrarVentana();
        ventana = Relleno("Ventana", raiz, new Color(0, 0, 0, .65f), true);
        var p = Caja("Panel", ventana, centro, Vector2.zero, new Vector2(740, alto), cPanel, spriteGrande, true, true);
        Texto(titulo, p, arrCen, new Vector2(0, -26), new Vector2(690, 56), 34, cAcento, TextAlignmentOptions.Center, true);
        Boton("VOLVER", p, abaCen, new Vector2(0, 28), new Vector2(250, 48), cBoton, CerrarVentana);
        return p;
    }
    public void CerrarVentana() { if (ventana != null) { Destroy(ventana.gameObject); ventana = null; } }
    public void MostrarInstrucciones()
    {
        var v = AbrirVentana("CÓMO JUGAR");
        Texto("Limpia el parque antes de que termine el tiempo.\n\nWASD: moverte · Shift: correr · Espacio: saltar\nE: recoger o depositar el objeto más cercano\nEsc: pausar · G: guía de flechas\n\nTu mochila admite " + Dificultad.LimiteMochila + " residuos.\nBusca el tacho de su categoría para entregarlos.\nRecoger: +10 · Entregar bien: +50 · Error: -" + Dificultad.Penalizacion + "\nLas flechas te llevan a la basura y a los tachos.\nEvita las manchas moradas y a los zombis de basura.\nSi ganas, el tiempo que sobre da puntos extra.",
              v, centro, new Vector2(0, 5), new Vector2(660, 330), 22);
    }
    public void MostrarCreditos()
    {
        var v = AbrirVentana("CRÉDITOS");
        Texto("Proyecto grupal · Desarrollo de Videojuegos\nUniversidad Continental\n\nAlexandra Antezana · Jade Yantas\nLuisana Napan · Denis Prudencio · Rosa Yauri\n\nEcoBot: reciclaje y consumo responsable\nEscenario: recursos incluidos en el proyecto original\nRobot rojo: modelo geométrico original de esta versión",
              v, centro, new Vector2(0, 5), new Vector2(660, 330), 22);
    }
    public void MostrarOpciones()
    {
        var v = AbrirVentana("AUDIO", 420);
        Texto("Volumen de efectos", v, centro, new Vector2(0, 50), new Vector2(660, 50), 26, cTexto, TextAlignmentOptions.Center, true);
        var baseSlider = Caja("Volumen", v, centro, new Vector2(0, -5), new Vector2(480, 22), cVacio, spritePildora);
        var llenar = Caja("Nivel", baseSlider, centro, Vector2.zero, new Vector2(480, 22), cAcento, spritePildora);
        llenar.anchorMin = Vector2.zero; llenar.anchorMax = Vector2.one; llenar.offsetMin = llenar.offsetMax = Vector2.zero;
        var mango = Caja("Control", baseSlider, centro, Vector2.zero, new Vector2(30, 40), cTexto, spriteGrande);
        var slider = baseSlider.gameObject.AddComponent<Slider>(); slider.fillRect = llenar; slider.handleRect = mango;
        slider.targetGraphic = mango.GetComponent<Image>(); slider.minValue = 0; slider.maxValue = 1; slider.value = EcoBotAudio.Volumen;
        mango.GetComponent<Image>().raycastTarget = true; baseSlider.GetComponent<Image>().raycastTarget = true;
        slider.onValueChanged.AddListener(EcoBotAudio.AjustarVolumen);
        Texto("El volumen se conserva al volver a abrir el juego.", v, centro, new Vector2(0, -70), new Vector2(660, 40), 20, cTenue);
    }
}
