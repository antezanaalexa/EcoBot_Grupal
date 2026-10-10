using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Controla la partida. Es la única fuente de puntos, vida, tiempo y resultado.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI textoPuntosAsset; // Referencia antigua conservada.
    public GameObject panelGameOver;
    public int vidasMaximas = 3;
    public int puntos = 0;
    public float duracionPartida = 300f;
    public int Vidas { get; private set; }
    public int Reciclados { get; private set; }
    public int TotalResiduos { get; private set; }
    public float Tiempo { get; private set; }
    public bool Terminado { get; private set; }
    public bool Pausado { get; private set; }
    public bool EnJuego { get { return !Terminado && !Pausado; } }
    float proximoDano;
    public EcoBotUI UI { get; private set; }

    void Awake() { Instance = this; Time.timeScale = 1f; Vidas = vidasMaximas; Tiempo = duracionPartida; }
    void Start()
    {
        EcoBotEscenario.Preparar();
        TotalResiduos = FindObjectsByType<BasuraItem>(FindObjectsSortMode.None).Length;
        UI = gameObject.AddComponent<EcoBotUI>();
        UI.CrearJuego(this);
        EcoBotInventario inventario = FindFirstObjectByType<EcoBotInventario>();
        if (inventario != null && inventario.GetComponent<EcoBotInteraccion>() == null)
            inventario.gameObject.AddComponent<EcoBotInteraccion>();
        if (inventario != null && inventario.GetComponent<RobotRojo>() == null)
            inventario.gameObject.AddComponent<RobotRojo>();
        EcoBotAudio.Preparar();
        MostrarAviso("Recoge con E y lleva cada residuo a su tacho. ¡Limpia el parque!", Color.white);
    }
    void Update()
    {
        if (!Terminado && Input.GetKeyDown(KeyCode.Escape)) CambiarPausa();
        if (!EnJuego) return;
        Tiempo = Mathf.Max(0, Tiempo - Time.deltaTime);
        if (Tiempo <= 0) Finalizar(false);
    }
    public void RecogerBasura(int cantidad=10) { SumarPuntos(cantidad); EcoBotAudio.Sonar(660); }
    public void SumarPuntos(int cantidad) { puntos = Mathf.Max(0, puntos + cantidad); }
    public void DepositarResiduo(bool esCorrecto)
    {
        if (!EnJuego) return;
        if (esCorrecto)
        {
            SumarPuntos(50); Reciclados++;
            MostrarAviso("¡Bien clasificado! +50 puntos", new Color(.3f,1f,.6f));
            EcoBotAudio.Sonar(880);
            if (TotalResiduos > 0 && Reciclados >= TotalResiduos) Finalizar(true);
        }
        else
        {
            SumarPuntos(-20);
            MostrarAviso("Tacho equivocado: -20 puntos. Conservas el residuo.", new Color(1f,.55f,.4f));
            EcoBotAudio.Sonar(180);
        }
    }
    public void RecibirDano(int cantidad)
    {
        if (!EnJuego || Time.time < proximoDano) return;
        proximoDano = Time.time + 2f;
        Vidas = Mathf.Max(0, Vidas - cantidad);
        MostrarAviso("¡Cuidado! Has perdido una vida.", Color.red);
        EcoBotAudio.Sonar(130);
        if (Vidas == 0) Finalizar(false);
    }
    public void MostrarAviso(string mensaje, Color color) { if (UI != null) UI.Aviso(mensaje,color); }
    public void CambiarPausa()
    {
        if (Terminado) return;
        Pausado = !Pausado; Time.timeScale = Pausado ? 0 : 1;
        UI.MostrarPausa(Pausado);
    }
    public void Finalizar(bool victoria)
    {
        if (Terminado) return;
        Terminado = true; Pausado = false; Time.timeScale = 0;
        UI.MostrarResultado(victoria);
        EcoBotAudio.Sonar(victoria ? 1040 : 160);
    }
    public void Reintentar() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void IrAlMenuPrincipal() { Time.timeScale = 1; SceneManager.LoadScene("MenuPrincipal"); }
    void OnDestroy() { if (Instance == this) Instance = null; Time.timeScale = 1; }
}
