using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    public string nombreEscenaJuego="Demo_Scene_1";
    public GameObject panelOpciones;
    EcoBotUI ui;
    void Start() { Time.timeScale=1; EcoBotAudio.Preparar(); ui=gameObject.AddComponent<EcoBotUI>(); ui.CrearMenu(this); }
    public void CargarJuego() { Time.timeScale=1; SceneManager.LoadScene(nombreEscenaJuego); }
    public void AbrirOpciones() { if(ui!=null) ui.MostrarOpciones(); }
    public void CerrarOpciones() { if(ui!=null) ui.CerrarVentana(); }
    public void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }
}
