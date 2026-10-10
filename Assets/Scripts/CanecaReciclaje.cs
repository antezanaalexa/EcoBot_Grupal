using UnityEngine;
public class CanecaReciclaje : MonoBehaviour
{
    public string nombreCaneca = "Tacho";
    public string tipoPermitido = "Organico";
    public void Depositar(EcoBotInventario inventario)
    {
        if (!GameManager.Instance.EnJuego) return;
        if (!inventario.TieneAlgunResiduo())
        { inventario.MostrarFeedback("Tu mochila está vacía.",Color.yellow); return; }
        bool correcto = inventario.DepositarResiduo(tipoPermitido);
        GameManager.Instance.DepositarResiduo(correcto);
    }
}
