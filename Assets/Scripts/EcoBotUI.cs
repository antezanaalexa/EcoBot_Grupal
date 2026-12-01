using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.EventSystems;

// Construye y actualiza toda la interfaz (menú, HUD, pausa, resultado) sin necesitar imágenes externas:
// los bordes redondeados, los corazones y las estrellas se dibujan por código.
// No decide las reglas del juego, solo muestra los datos del GameManager.
public class EcoBotUI : MonoBehaviour
{
    // ---------- Paleta ----------
    static readonly Color cPanel = new Color(.05f, .09f, .12f, .92f);
    static readonly Color cPanel2 = new Color(.1f, .17f, .21f, 1f);
    static readonly Color cAcento = new Color(.18f, .74f, .52f, 1f);
    static readonly Color cTexto = new Color(.93f, .97f, .95f, 1f);
    static readonly Color cTenue = new Color(.6f, .72f, .72f, 1f);
    static readonly Color cRojo = new Color(.95f, .27f, .32f, 1f);
    static readonly Color cAmbar = new Color(1f, .72f, .25f, 1f);
    static readonly Color cOro = new Color(1f, .8f, .2f, 1f);
    static readonly Color cVacio = new Color(.2f, .27f, .31f, 1f);
    static readonly Color cBoton = new Color(.16f, .27f, .33f, 1f);
    static readonly Color cFondo = new Color(.035f, .075f, .1f, 1f);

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
        spriteGrande = Redondeado(64, 18);
        spritePildora = Redondeado(32, 15);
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
        if (v >= .05f && v <= .95f) return Mathf.Abs(u) <= (.95f - v) / .9f * .75f; // punta
        return v >= -.9f && v < .05f && Mathf.Abs(u) <= .22f;                        // cuerpo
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
    //  Herramientas para construir la interfaz
    // =====================================================================
    void PrepararCanvas()
    {
        PrepararSprites();
        // Se oculta la UI vieja y se conservan sus objetos en la escena.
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
    // El pivote es igual al ancla: así "pos" es la distancia desde esa esquina/borde del padre.
    RectTransform Nodo(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
    {
        var obj = new GameObject(nombre, typeof(RectTransform)); obj.transform.SetParent(padre, false);
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = ancla; r.pivot = ancla; r.anchoredPosition = pos; r.sizeDelta = tam;
        return r;
    }
    RectTransform Caja(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, Color color, Sprite sprite = null, bool cortado = true)
    {
        var r = Nodo(nombre, padre, ancla, pos, tam);
        var img = r.gameObject.AddComponent<Image>(); img.color = color; img.raycastTarget = false;
        if (sprite != null) { img.sprite = sprite; img.type = cortado ? Image.Type.Sliced : Image.Type.Simple; }
        return r;
    }
    // Capa que cubre toda la pantalla. Si "bloquear" es true, impide hacer clic en lo que hay detrás.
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
        if (negrita) t.fontStyle = FontStyles.Bold;
        return t;
    }
    RectTransform Boton(string titulo, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, Color color, UnityAction accion, int tamLetra = 22)
    {
        var r = Caja(titulo, padre, ancla, pos, tam, color, spriteGrande);
        var img = r.GetComponent<Image>(); img.raycastTarget = true;
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = img;
        ColorBlock c = b.colors;
        c.normalColor = new Color(.9f, .9f, .9f); c.highlightedColor = Color.white;
        c.pressedColor = new Color(.7f, .7f, .7f); c.selectedColor = new Color(.9f, .9f, .9f); c.fadeDuration = .08f;
        b.colors = c;
        b.onClick.AddListener(() => EcoBotAudio.Sonar(520)); b.onClick.AddListener(accion);
        Texto(titulo, r, centro, Vector2.zero, tam, tamLetra, Color.white, TextAlignmentOptions.Center, true);
        return r;
    }
    static Color ColorResiduo(string tipo)
    {
        switch ((tipo ?? "").Trim().ToLowerInvariant())
        {
            case "plastico": case "plástico": return new Color(.95f, .76f, .2f);
            case "papel": return new Color(.35f, .62f, .95f);
            case "vidrio": return new Color(.3f, .85f, .6f);
            case "organico": case "orgánico": return new Color(.8f, .52f, .3f);
            case "metal": return new Color(.7f, .75f, .82f);
            default: return cTenue;
        }
    }

    // =====================================================================
    //  Menú principal
    // =====================================================================
    public void CrearMenu(MenuManager controlador)
    {
        menu = controlador; PrepararCanvas();
        Relleno("Fondo", raiz, cFondo, false);
        var tarjeta = Caja("Menu", raiz, centro, new Vector2(-300, 0), new Vector2(520, 620), cPanel, spriteGrande);
        Texto("ECOBOT", tarjeta, arrCen, new Vector2(0, -26), new Vector2(480, 84), 72, cAcento, TextAlignmentOptions.Center, true);
        Texto("Un pequeño robot. Un parque por recuperar.", tarjeta, arrCen, new Vector2(0, -110), new Vector2(480, 30), 20, cTenue);
        Texto("DIFICULTAD", tarjeta, arrCen, new Vector2(0, -158), new Vector2(480, 22), 14, cTenue, TextAlignmentOptions.Center, true);
        botonesNivel = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            NivelDificultad nivel = (NivelDificultad)i;
            RectTransform b = Boton(Dificultad.NombreDe(nivel), tarjeta, arrCen, new Vector2(-158 + i * 158, -182), new Vector2(150, 44),
                                    Dificultad.ColorDe(nivel), () => { Dificultad.Actual = nivel; ActualizarDificultadMenu(); }, 17);
            botonesNivel[i] = b.GetComponent<Image>();
        }
        txtDescripcion = Texto("", tarjeta, arrCen, new Vector2(0, -236), new Vector2(470, 46), 16, cTenue);
        Boton("JUGAR", tarjeta, arrCen, new Vector2(0, -296), new Vector2(466, 56), cAcento, menu.CargarJuego, 28);
        Boton("INSTRUCCIONES", tarjeta, arrCen, new Vector2(0, -364), new Vector2(466, 46), cBoton, MostrarInstrucciones, 20);
        Boton("AUDIO", tarjeta, arrCen, new Vector2(0, -420), new Vector2(466, 46), cBoton, MostrarOpciones, 20);
        Boton("CRÉDITOS", tarjeta, arrCen, new Vector2(0, -476), new Vector2(466, 46), cBoton, MostrarCreditos, 20);
        Boton("SALIR", tarjeta, arrCen, new Vector2(0, -532), new Vector2(466, 46), cBoton, menu.SalirDelJuego, 20);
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
        // El menú muestra el mismo modelo 3D que se usa durante la partida.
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
        Texto("Tu misión: devolverle la vida al parque", raiz, centro, new Vector2(320, -250), new Vector2(520, 50), 24, cTexto, TextAlignmentOptions.Center, true);
    }

    // =====================================================================
    //  HUD de la partida
    // =====================================================================
    public void CrearJuego(GameManager controlador)
    {
        gm = controlador; inventario = FindFirstObjectByType<EcoBotInventario>(); PrepararCanvas();

        // --- Vidas (arriba a la izquierda) ---
        var pv = Caja("Vidas", raiz, arrIzq, new Vector2(20, -20), new Vector2(300, 76), cPanel, spriteGrande);
        Texto("VIDAS", pv, arrIzq, new Vector2(18, -10), new Vector2(120, 20), 14, cTenue, TextAlignmentOptions.Left, true);
        corazones = new Image[gm.vidasMaximas];
        for (int i = 0; i < corazones.Length; i++)
            corazones[i] = Caja("Corazon", pv, arrIzq, new Vector2(18 + i * 42, -32), new Vector2(36, 36), cRojo, spriteCorazon, false).GetComponent<Image>();
        var nivel = Caja("Nivel", raiz, arrIzq, new Vector2(20, -104), new Vector2(160, 30), Dificultad.ColorNivel, spritePildora);
        Texto("NIVEL " + Dificultad.Nombre, nivel, centro, Vector2.zero, new Vector2(160, 30), 15, Color.white, TextAlignmentOptions.Center, true);

        // --- Puntos y tiempo (arriba a la derecha) ---
        var pm = Caja("Marcadores", raiz, arrDer, new Vector2(-20, -20), new Vector2(340, 86), cPanel, spriteGrande);
        Texto("PUNTOS", pm, arrIzq, new Vector2(18, -10), new Vector2(140, 20), 14, cTenue, TextAlignmentOptions.Left, true);
        puntos = Texto("0", pm, arrIzq, new Vector2(18, -28), new Vector2(150, 38), 30, cTexto, TextAlignmentOptions.Left, true);
        Texto("TIEMPO", pm, arrIzq, new Vector2(186, -10), new Vector2(140, 20), 14, cTenue, TextAlignmentOptions.Left, true);
        tiempo = Texto("00:00", pm, arrIzq, new Vector2(186, -28), new Vector2(140, 38), 30, cTexto, TextAlignmentOptions.Left, true);
        var fondoTiempo = Caja("BarraTiempo", pm, abaIzq, new Vector2(18, 12), new Vector2(304, 8), cVacio, spritePildora);
        barraTiempo = CrearRelleno(fondoTiempo, cAcento); barraTiempoImg = barraTiempo.GetComponent<Image>();

        // --- Progreso de limpieza (arriba al centro) ---
        var pp = Caja("Progreso", raiz, arrCen, new Vector2(0, -20), new Vector2(520, 70), cPanel, spriteGrande);
        Texto("LIMPIEZA DEL PARQUE", pp, arrIzq, new Vector2(18, -9), new Vector2(300, 22), 15, cTenue, TextAlignmentOptions.Left, true);
        progreso = Texto("0 / 0", pp, arrDer, new Vector2(-18, -5), new Vector2(160, 28), 22, cTexto, TextAlignmentOptions.Right, true);
        var fondoProgreso = Caja("BarraProgreso", pp, abaIzq, new Vector2(18, 14), new Vector2(484, 14), cVacio, spritePildora);
        barraProgreso = CrearRelleno(fondoProgreso, cAcento);

        // --- Avisos (debajo del progreso) ---
        avisoPanel = Caja("Aviso", raiz, arrCen, new Vector2(0, -104), new Vector2(620, 60), cPanel, spriteGrande);
        aviso = Texto("", avisoPanel, centro, Vector2.zero, new Vector2(590, 56), 20, cTexto, TextAlignmentOptions.Center, true);
        avisoPanel.gameObject.SetActive(false);

        // --- Indicación de la tecla E ---
        panelInteraccion = Caja("Interaccion", raiz, abaCen, new Vector2(0, 150), new Vector2(400, 52), cPanel, spriteGrande);
        var tecla = Caja("Tecla", panelInteraccion, cenIzq, new Vector2(10, 0), new Vector2(36, 36), cTexto, spriteGrande);
        Texto("E", tecla, centro, Vector2.zero, new Vector2(36, 36), 24, cFondo, TextAlignmentOptions.Center, true);
        txtInteraccion = Texto("", panelInteraccion, cenIzq, new Vector2(58, 0), new Vector2(330, 40), 20, cTexto, TextAlignmentOptions.Left, true);
        panelInteraccion.gameObject.SetActive(false);

        // --- Mochila (abajo al centro) ---
        int n = inventario != null ? inventario.limiteInventario : 3;
        float ancho = n * 200 + 18;
        var pmoch = Caja("Mochila", raiz, abaCen, new Vector2(0, 26), new Vector2(ancho, 104), cPanel, spriteGrande);
        Texto("MOCHILA", pmoch, arrIzq, new Vector2(18, -8), new Vector2(150, 20), 14, cTenue, TextAlignmentOptions.Left, true);
        mochilaConteo = Texto("", pmoch, arrDer, new Vector2(-18, -8), new Vector2(100, 20), 14, cTenue, TextAlignmentOptions.Right, true);
        slots = new SlotUI[n];
        for (int i = 0; i < n; i++)
        {
            var s = new SlotUI();
            var fondo = Caja("Slot", pmoch, arrIzq, new Vector2(14 + i * 200, -32), new Vector2(190, 62), cVacio, spriteGrande);
            s.fondo = fondo.GetComponent<Image>();
            s.chip = Caja("Color", fondo, cenIzq, new Vector2(10, 0), new Vector2(8, 40), cVacio, spritePildora).GetComponent<Image>();
            s.nombre = Texto("", fondo, arrIzq, new Vector2(28, -10), new Vector2(156, 24), 16, cTexto, TextAlignmentOptions.Left, true);
            s.nombre.overflowMode = TextOverflowModes.Ellipsis;
            s.categoria = Texto("", fondo, arrIzq, new Vector2(28, -34), new Vector2(156, 20), 14, cTenue, TextAlignmentOptions.Left, true);
            slots[i] = s;
        }
        Texto("WASD mover   ·   Shift correr   ·   Espacio saltar   ·   E interactuar   ·   G guía   ·   Esc pausa", raiz, abaCen, new Vector2(0, 5), new Vector2(1000, 20), 14, cTenue);

        // --- Guía: flechas hacia la basura y los tachos + rayos de luz sobre cada residuo ---
        basuras = FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
        tachos = FindObjectsByType<CanecaReciclaje>(FindObjectsSortMode.None);
        marcadores = new GameObject("Guia marcadores").transform;
        foreach (BasuraItem b in basuras) MarcadorBasura.Crear(b, ColorResiduo(b.tipoResiduo), marcadores);
        guiaBasura = CrearGuia(new Vector2(-20, -116));
        guiaTacho = CrearGuia(new Vector2(-20, -198));

        // --- Pausa ---
        pausa = Relleno("Pausa", raiz, new Color(0, 0, 0, .6f), true);
        var pp2 = Caja("Panel", pausa, centro, Vector2.zero, new Vector2(420, 440), cPanel, spriteGrande);
        Texto("PAUSA", pp2, arrCen, new Vector2(0, -22), new Vector2(380, 60), 44, cTexto, TextAlignmentOptions.Center, true);
        Boton("CONTINUAR", pp2, arrCen, new Vector2(0, -100), new Vector2(340, 48), cAcento, gm.CambiarPausa);
        Boton("REINICIAR", pp2, arrCen, new Vector2(0, -158), new Vector2(340, 48), cBoton, gm.Reintentar);
        Boton("AUDIO", pp2, arrCen, new Vector2(0, -216), new Vector2(340, 48), cBoton, MostrarOpciones);
        Boton("INSTRUCCIONES", pp2, arrCen, new Vector2(0, -274), new Vector2(340, 48), cBoton, MostrarInstrucciones);
        Boton("MENÚ PRINCIPAL", pp2, arrCen, new Vector2(0, -332), new Vector2(340, 48), cBoton, gm.IrAlMenuPrincipal);
        pausa.gameObject.SetActive(false);
    }
    GuiaUI CrearGuia(Vector2 pos)
    {
        var g = new GuiaUI();
        g.panel = Caja("Guia", raiz, arrDer, pos, new Vector2(300, 74), cPanel, spriteGrande);
        g.flecha = Caja("Flecha", g.panel, cenIzq, new Vector2(38, 0), new Vector2(46, 46), cAmbar, spriteFlecha, false);
        g.flecha.pivot = new Vector2(.5f, .5f); // gira sobre su centro
        g.flechaImg = g.flecha.GetComponent<Image>();
        g.titulo = Texto("", g.panel, arrIzq, new Vector2(70, -10), new Vector2(222, 20), 13, cTenue, TextAlignmentOptions.Left, true);
        g.detalle = Texto("", g.panel, arrIzq, new Vector2(70, -33), new Vector2(222, 30), 18, cTexto, TextAlignmentOptions.Left, true);
        g.detalle.overflowMode = TextOverflowModes.Ellipsis;
        g.panel.gameObject.SetActive(false);
        return g;
    }
    void MostrarGuia(GuiaUI g, string titulo, string nombre, Vector3 destino, Color color, Transform jugador, Vector3 adelante)
    {
        Vector3 dir = destino - jugador.position; dir.y = 0;
        float angulo = Vector3.SignedAngle(adelante, dir, Vector3.up); // positivo = el destino está a tu derecha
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

        // Basura más cercana (solo si la mochila tiene espacio).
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

        // Tacho más cercano que acepte algo de lo que llevas en la mochila.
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
    // Barra que se llena según anchorMax.x (de 0 a 1).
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
                s.fondo.color = Color.Lerp(cPanel2, c, .22f); s.chip.color = c;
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
        aviso.text = mensaje; aviso.color = color; ocultarAviso = Time.unscaledTime + 3.5f;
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
        var p = Caja("Panel", resultado, centro, Vector2.zero, new Vector2(640, victoria ? 640 : 580), cPanel, spriteGrande);
        string titulo = !victoria ? "MISIÓN SIN COMPLETAR" : (haySiguiente ? "¡VICTORIA!" : "¡JUEGO COMPLETADO!");
        Texto(titulo, p, arrCen, new Vector2(0, -26), new Vector2(600, 60), 44,
              victoria ? cAcento : new Color(1f, .5f, .45f), TextAlignmentOptions.Center, true);
        float yTexto = -100;
        if (victoria)
        {
            for (int i = 0; i < 3; i++)
                Caja("Estrella", p, arrCen, new Vector2(-80 + i * 80, -96), new Vector2(64, 64), i < gm.Estrellas ? cOro : cVacio, spriteEstrella, false);
            yTexto = -180;
        }
        string motivo = !victoria ? (gm.Vidas == 0 ? "Te quedaste sin vidas." : "Se terminó el tiempo.")
                      : (haySiguiente ? "¡Parque limpio! ¿Te animas al siguiente nivel?" : "¡Recuperaste el parque en el nivel más difícil!");
        string detalle = "Nivel: " + Dificultad.Nombre + "\nPuntos: " + gm.puntos;
        if (victoria && gm.BonusVictoria > 0) detalle += "  (incluye +" + gm.BonusVictoria + " por tiempo)";
        detalle += "\nReciclados: " + gm.Reciclados + " / " + gm.TotalResiduos;
        if (victoria) detalle += "\nRécord: " + Dificultad.Record + (gm.NuevoRecord ? "  ¡NUEVO RÉCORD!" : "");
        Texto(motivo + "\n\n" + detalle, p, arrCen, new Vector2(0, yTexto), new Vector2(580, 190), 22);

        float y = 32; // los botones se apilan desde abajo
        Boton("MENÚ PRINCIPAL", p, abaCen, new Vector2(0, y), new Vector2(340, 48), cBoton, gm.IrAlMenuPrincipal); y += 60;
        Boton(victoria ? "REPETIR NIVEL" : "VOLVER A JUGAR", p, abaCen, new Vector2(0, y), new Vector2(340, 48), haySiguiente ? cBoton : cAcento, gm.Reintentar); y += 60;
        if (haySiguiente)
            Boton("SIGUIENTE NIVEL: " + Dificultad.NombreDe(siguiente), p, abaCen, new Vector2(0, y), new Vector2(420, 52), Dificultad.ColorDe(siguiente), gm.SiguienteNivel, 22);
    }
    RectTransform AbrirVentana(string titulo, float alto = 520)
    {
        CerrarVentana();
        ventana = Relleno("Ventana", raiz, new Color(0, 0, 0, .65f), true);
        var p = Caja("Panel", ventana, centro, Vector2.zero, new Vector2(720, alto), cPanel, spriteGrande);
        Texto(titulo, p, arrCen, new Vector2(0, -22), new Vector2(680, 56), 36, cAcento, TextAlignmentOptions.Center, true);
        Boton("VOLVER", p, abaCen, new Vector2(0, 24), new Vector2(240, 46), cBoton, CerrarVentana);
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
