using UnityEngine;
// Una sola lectura de E impide recoger varios objetos o depositar en varios tachos a la vez.
public class EcoBotInteraccion : MonoBehaviour
{
    public float alcance = 2.2f;
    EcoBotInventario inventario;
    BasuraItem[] residuos;
    CanecaReciclaje[] tachos;
    void Start()
    {
        inventario = GetComponent<EcoBotInventario>();
        residuos = FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
        tachos = FindObjectsByType<CanecaReciclaje>(FindObjectsSortMode.None);
    }
    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.UI == null || !gm.EnJuego) return;
        float menorDistancia = alcance;
        BasuraItem residuoElegido = null;
        CanecaReciclaje tachoElegido = null;
        foreach (BasuraItem residuo in residuos)
        {
            if (residuo == null || !residuo.gameObject.activeInHierarchy) continue;
            float distancia = Vector3.Distance(transform.position,residuo.transform.position);
            if (distancia < menorDistancia) { menorDistancia=distancia; residuoElegido=residuo; }
        }
        foreach (CanecaReciclaje tacho in tachos)
        {
            float distancia = Vector3.Distance(transform.position,tacho.transform.position);
            if (distancia < menorDistancia) { menorDistancia=distancia; tachoElegido=tacho; residuoElegido=null; }
        }
        string mensaje = "";
        if (residuoElegido != null) mensaje = "[E] Recoger " + residuoElegido.nombreItem;
        if (tachoElegido != null) mensaje = "[E] Depositar · " + tachoElegido.tipoPermitido;
        gm.UI.IndicarInteraccion(mensaje);
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (tachoElegido != null) tachoElegido.Depositar(inventario);
        else if (residuoElegido != null) residuoElegido.Recoger(inventario);
    }
}
