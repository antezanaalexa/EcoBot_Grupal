using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.EventSystems;

// Construye y actualiza la interfaz. No decide las reglas del juego.
public class EcoBotUI : MonoBehaviour
{
    GameManager gm;
    MenuManager menu;
    RectTransform raiz, ventana, pausa, resultado;
    TextMeshProUGUI vida, puntos, tiempo, progreso, mochila, aviso, indicacion;
    float ocultarAviso;
    EcoBotInventario inventario;
    RenderTexture retratoRender;
    Color fondo=new Color(.035f,.09f,.12f,.94f);
    Color verde=new Color(.12f,.48f,.35f,1f);
    Color claro=new Color(.91f,.97f,.94f);
    void PrepararCanvas()
    {
        // Se oculta la UI vieja y se conservan sus objetos en la escena.
        foreach(Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) canvas.gameObject.SetActive(false);
        if(FindFirstObjectByType<EventSystem>()==null)
        {
            var eventos=new GameObject("EventSystem",typeof(EventSystem));
            eventos.AddComponent<StandaloneInputModule>();
        }
        GameObject obj=new GameObject("EcoBot UI",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var c=obj.GetComponent<Canvas>(); c.renderMode=RenderMode.ScreenSpaceOverlay; c.sortingOrder=100;
        var esc=obj.GetComponent<CanvasScaler>(); esc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        esc.referenceResolution=new Vector2(1280,720); esc.matchWidthOrHeight=.5f;
        raiz=obj.GetComponent<RectTransform>();
    }
    RectTransform Caja(string nombre,Transform padre,Vector2 centro,Vector2 tamano,Color color)
    {
        var obj=new GameObject(nombre,typeof(RectTransform),typeof(Image)); obj.transform.SetParent(padre,false);
        var r=obj.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);
        r.sizeDelta=tamano; r.anchoredPosition=centro; obj.GetComponent<Image>().color=color; return r;
    }
    TextMeshProUGUI Texto(string texto,Transform padre,Vector2 centro,Vector2 tamano,int tam=24)
    {
        var obj=new GameObject("Texto",typeof(RectTransform),typeof(TextMeshProUGUI)); obj.transform.SetParent(padre,false);
        var t=obj.GetComponent<TextMeshProUGUI>(); t.text=texto; t.fontSize=tam; t.color=claro;
        t.alignment=TextAlignmentOptions.Center; t.raycastTarget=false;
        t.rectTransform.anchorMin=t.rectTransform.anchorMax=new Vector2(.5f,.5f);
        t.rectTransform.sizeDelta=tamano; t.rectTransform.anchoredPosition=centro; return t;
    }
    void Boton(string titulo,Transform padre,float y,UnityAction accion)
    {
        var r=Caja(titulo,padre,new Vector2(0,y),new Vector2(330,48),verde);
        var b=r.gameObject.AddComponent<Button>(); b.targetGraphic=r.GetComponent<Image>();
        ColorBlock colores=b.colors; colores.highlightedColor=new Color(.75f,1,.8f); b.colors=colores;
        b.onClick.AddListener(()=>EcoBotAudio.Sonar(520)); b.onClick.AddListener(accion);
        Texto(titulo,r,Vector2.zero,new Vector2(320,44));
    }
    public void CrearMenu(MenuManager controlador)
    {
        menu=controlador; PrepararCanvas();
        Caja("Fondo",raiz,Vector2.zero,new Vector2(3000,2000),new Color(.035f,.075f,.1f,.97f));
        var tarjeta=Caja("Menu",raiz,new Vector2(-230,0),new Vector2(550,580),fondo);
        Texto("ECOBOT",tarjeta,new Vector2(0,218),new Vector2(500,80),64);
        Texto("Un pequeño robot. Un parque por recuperar.",tarjeta,new Vector2(0,154),new Vector2(500,65),21);
        Boton("JUGAR",tarjeta, 60, menu.CargarJuego);
        Boton("INSTRUCCIONES",tarjeta,0,MostrarInstrucciones);
        Boton("AUDIO",tarjeta,-60,MostrarOpciones);
        Boton("CRÉDITOS",tarjeta,-120,MostrarCreditos);
        Boton("SALIR",tarjeta,-180,menu.SalirDelJuego);
        Texto("Recoge · Clasifica · Recicla",tarjeta,new Vector2(0,-246),new Vector2(490,40),19);
        CrearRetrato();
    }
    void CrearRetrato()
    {
        // El menú muestra el mismo modelo 3D que se usa durante la partida.
        var modelo=new GameObject("EcoBot vista previa"); modelo.transform.position=new Vector3(0,0,0);
        modelo.AddComponent<RobotRojo>(); modelo.layer=30;
        var camObj=new GameObject("Camara retrato"); var cam=camObj.AddComponent<Camera>();
        camObj.transform.position=new Vector3(0,1.1f,4.2f); camObj.transform.LookAt(new Vector3(0,1.05f,0));
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.035f,.075f,.1f,1);
        cam.cullingMask=1<<30; cam.fieldOfView=36;
        RenderTexture render=new RenderTexture(640,640,16); retratoRender=render; cam.targetTexture=render;
        var retrato=new GameObject("Retrato",typeof(RectTransform),typeof(RawImage));
        retrato.transform.SetParent(raiz,false); var panel=retrato.GetComponent<RectTransform>();
        panel.anchorMin=panel.anchorMax=new Vector2(.5f,.5f); panel.anchoredPosition=new Vector2(335,20); panel.sizeDelta=new Vector2(500,500);
        var imagen=retrato.GetComponent<RawImage>(); imagen.texture=render; imagen.raycastTarget=false;
        var luz=new GameObject("Luz retrato"); var l=luz.AddComponent<Light>(); l.type=LightType.Directional;
        l.intensity=1.4f; l.cullingMask=1<<30; luz.transform.rotation=Quaternion.Euler(35,-25,0);
        Texto("Tu misión: devolverle la vida al parque",raiz,new Vector2(330,-260),new Vector2(510,70),25);
    }
    public void CrearJuego(GameManager controlador)
    {
        gm=controlador; inventario=FindFirstObjectByType<EcoBotInventario>(); PrepararCanvas();
        var izq=Caja("Vida",raiz,new Vector2(-445,302),new Vector2(350,74),fondo);
        vida=Texto("",izq,Vector2.zero,new Vector2(330,65),26);
        var der=Caja("Marcadores",raiz,new Vector2(425,302),new Vector2(390,74),fondo);
        puntos=Texto("",der,new Vector2(-88,0),new Vector2(180,60),24);
        tiempo=Texto("",der,new Vector2(98,0),new Vector2(180,60),24);
        var objetivo=Caja("Objetivo",raiz,new Vector2(0,228),new Vector2(650,48),fondo);
        progreso=Texto("",objetivo,Vector2.zero,new Vector2(630,44),22);
        var bolsa=Caja("Mochila",raiz,new Vector2(0,-288),new Vector2(790,94),fondo);
        mochila=Texto("",bolsa,Vector2.zero,new Vector2(760,90),21);
        indicacion=Texto("",raiz,new Vector2(0,-185),new Vector2(950,50),26);
        aviso=Texto("",raiz,new Vector2(0,155),new Vector2(950,90),23);
        Texto("WASD: mover   Shift: correr   Espacio: saltar   E: interactuar   Esc: pausa",raiz,new Vector2(0,-345),new Vector2(1200,28),17);
        pausa=Caja("Pausa",raiz,Vector2.zero,new Vector2(520,520),fondo);
        Texto("PAUSA",pausa,new Vector2(0,200),new Vector2(490,70),40);
        Boton("CONTINUAR",pausa,100,gm.CambiarPausa);
        Boton("REINICIAR",pausa,40,gm.Reintentar);
        Boton("AUDIO",pausa,-20,MostrarOpciones);
        Boton("MENÚ PRINCIPAL",pausa,-80,gm.IrAlMenuPrincipal);
        Boton("INSTRUCCIONES",pausa,-140,MostrarInstrucciones);
        pausa.gameObject.SetActive(false);
    }
    void Update()
    {
        if(gm==null) return;
        vida.text="VIDA  " + gm.Vidas + " / " + gm.vidasMaximas;
        puntos.text="PUNTOS  " + gm.puntos;
        tiempo.text="TIEMPO  " + Mathf.FloorToInt(gm.Tiempo/60).ToString("00")+":"+Mathf.FloorToInt(gm.Tiempo%60).ToString("00");
        tiempo.color=gm.Tiempo<30 ? new Color(1,.55f,.4f) : claro;
        progreso.text="RECICLA EL PARQUE    " + gm.Reciclados + " / " + gm.TotalResiduos + " entregados";
        var inv=inventario;
        if(inv!=null)
        {
            string texto="MOCHILA  "+inv.listaInventario.Count+" / "+inv.limiteInventario+"\n";
            for(int i=0;i<inv.limiteInventario;i++)
            {
                texto += i<inv.listaInventario.Count ? "["+inv.listaInventario[i].nombreMostrado+" · "+inv.listaInventario[i].tipoCategoria+"]" : "[Vacío]";
                if(i<inv.limiteInventario-1) texto+="   ";
            }
            mochila.text=texto;
        }
        if(Time.unscaledTime>ocultarAviso) aviso.text="";
    }
    void OnDestroy() { if(retratoRender!=null) { retratoRender.Release(); Destroy(retratoRender); } }
    public void Aviso(string mensaje,Color color) { if(aviso==null)return; aviso.text=mensaje; aviso.color=color; ocultarAviso=Time.unscaledTime+3.5f; }
    public void IndicarInteraccion(string mensaje) { if(indicacion!=null) indicacion.text=mensaje; }
    public void MostrarPausa(bool activa) { if(!activa) CerrarVentana(); pausa.gameObject.SetActive(activa); }
    public void MostrarResultado(bool victoria)
    {
        CerrarVentana(); pausa.gameObject.SetActive(false);
        resultado=Caja("Resultado",raiz,Vector2.zero,new Vector2(690,520),fondo);
        Texto(victoria ? "¡PARQUE RECUPERADO!" : "MISIÓN SIN COMPLETAR",resultado,new Vector2(0,190),new Vector2(660,80),36);
        string motivo= victoria ? "¡Cada residuo en su lugar hace la diferencia!" : (gm.Vidas==0 ? "Te quedaste sin vidas." : "Se terminó el tiempo.");
        Texto(motivo+"\n\nPuntos: "+gm.puntos+"\nReciclados: "+gm.Reciclados+" / "+gm.TotalResiduos,resultado,new Vector2(0,60),new Vector2(650,180),24);
        Boton("VOLVER A JUGAR",resultado,-90,gm.Reintentar);
        Boton("MENÚ PRINCIPAL",resultado,-155,gm.IrAlMenuPrincipal);
    }
    RectTransform AbrirVentana(string titulo)
    {
        CerrarVentana(); ventana=Caja(titulo,raiz,Vector2.zero,new Vector2(760,550),fondo);
        Texto(titulo,ventana,new Vector2(0,210),new Vector2(720,70),36);
        Boton("VOLVER",ventana,-210,CerrarVentana); return ventana;
    }
    public void CerrarVentana() { if(ventana!=null) { Destroy(ventana.gameObject); ventana=null; } }
    public void MostrarInstrucciones()
    {
        var v=AbrirVentana("CÓMO JUGAR");
        Texto("Limpia el parque antes de que termine el tiempo.\n\nWASD: moverte · Shift: correr · Espacio: saltar\nE: recoger o depositar el objeto más cercano\nEsc: pausar la partida\n\nTu mochila admite tres residuos.\nBusca el tacho de su categoría para entregarlos.\nRecoger: +10 · Entregar bien: +50 · Error: -20\nEvita las manchas moradas: dañan al robot.\nLa limpieza avanza al entregar los residuos.",v,new Vector2(0,-5),new Vector2(710,340),23);
    }
    public void MostrarCreditos()
    {
        var v=AbrirVentana("CRÉDITOS");
        Texto("Proyecto grupal · Desarrollo de Videojuegos\nUniversidad Continental\n\nAlexandra Antezana · Jade Yantas\nLuisana Napan · Denis Prudencio · Rosa Yauri\n\nEcoBot: reciclaje y consumo responsable\nEscenario: recursos incluidos en el proyecto original\nRobot rojo: modelo geométrico original de esta versión",v,new Vector2(0,0),new Vector2(710,330),23);
    }
    public void MostrarOpciones()
    {
        var v=AbrirVentana("AUDIO");
        Texto("Volumen de efectos",v,new Vector2(0,95),new Vector2(680,55),27);
        var baseSlider=Caja("Volumen",v,new Vector2(0,15),new Vector2(480,26),new Color(.2f,.25f,.3f));
        var llenar=Caja("Nivel",baseSlider,Vector2.zero,new Vector2(480,26),verde);
        llenar.anchorMin=Vector2.zero; llenar.anchorMax=Vector2.one; llenar.offsetMin=llenar.offsetMax=Vector2.zero;
        var mango=Caja("Control",baseSlider,Vector2.zero,new Vector2(28,42),claro);
        var slider=baseSlider.gameObject.AddComponent<Slider>(); slider.fillRect=llenar; slider.handleRect=mango;
        slider.targetGraphic=mango.GetComponent<Image>(); slider.minValue=0; slider.maxValue=1; slider.value=EcoBotAudio.Volumen;
        slider.onValueChanged.AddListener(EcoBotAudio.AjustarVolumen);
        Texto("El volumen se conserva al volver a abrir el juego.",v,new Vector2(0,-80),new Vector2(690,80),22);
    }
}
