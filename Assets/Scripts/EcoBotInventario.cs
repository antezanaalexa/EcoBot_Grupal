using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ItemResiduo
{
    public string nombreMostrado;
    public string tipoCategoria;
    public ItemResiduo(string nombre, string categoria) { nombreMostrado = nombre; tipoCategoria = categoria; }
}
// Sólo guarda residuos. Puntos y vida pertenecen al GameManager.
public class EcoBotInventario : MonoBehaviour
{
    public int limiteInventario = 3;
    public List<ItemResiduo> listaInventario = new List<ItemResiduo>();
    // Se conservan referencias antiguas para no romper la escena original.
    public Slider barraVidaUI;
    public TextMeshProUGUI textoFeedbackUI, textoPuntos, textoSlot1, textoSlot2, textoSlot3;
    public int vidasActuales { get { return GameManager.Instance != null ? GameManager.Instance.Vidas : 3; } }
    public bool AgregarResiduo(string nombre, string categoria, int puntos)
    {
        if (listaInventario.Count >= limiteInventario)
        {
            MostrarFeedback("Mochila llena: visita los tachos para vaciarla.", Color.yellow); return false;
        }
        listaInventario.Add(new ItemResiduo(nombre, categoria.Trim()));
        MostrarFeedback("Recogiste " + nombre + " · +" + puntos + " puntos", Color.white);
        return true;
    }
    public bool TieneResiduo(string categoria)
    {
        foreach (ItemResiduo item in listaInventario)
            if (string.Equals(item.tipoCategoria,categoria.Trim(),System.StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
    public bool TieneAlgunResiduo() { return listaInventario.Count > 0; }
    public bool DepositarResiduo(string categoria)
    {
        for (int i=0; i<listaInventario.Count; i++)
            if (string.Equals(listaInventario[i].tipoCategoria,categoria.Trim(),System.StringComparison.OrdinalIgnoreCase))
            { listaInventario.RemoveAt(i); return true; }
        return false;
    }
    public void RestarPuntos(int cantidad) { if (GameManager.Instance != null) GameManager.Instance.SumarPuntos(-cantidad); }
    public void RecibirDano(int cantidad) { if (GameManager.Instance != null) GameManager.Instance.RecibirDano(cantidad); }
    public void MostrarFeedback(string mensaje,Color color)
    { if (GameManager.Instance != null) GameManager.Instance.MostrarAviso(mensaje,color); }
    public void ActualizarHUD() { } // La nueva UI lee los datos sin duplicarlos.
}
