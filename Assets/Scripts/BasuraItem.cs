using UnityEngine;
// Describe un residuo. EcoBotInteraccion decide cuál recoger con E.
public class BasuraItem : MonoBehaviour
{
    public string nombreItem = "Residuo";
    public string tipoResiduo = "Organico";
    public int puntosPorRecoger = 10;
    bool recogido;
    public void Recoger(EcoBotInventario inventario)
    {
        if (recogido || !GameManager.Instance.EnJuego) return;
        if (!inventario.AgregarResiduo(nombreItem,tipoResiduo,puntosPorRecoger)) return;
        recogido = true;
        GameManager.Instance.RecogerBasura(puntosPorRecoger);
        RobotRojo robot = inventario.GetComponent<RobotRojo>();
        if (robot != null) robot.AnimarRecogida();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
