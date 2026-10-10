using UnityEngine;
// El trigger detecta contacto. GameManager limita el daño a una vez cada dos segundos.
public class EcoBotPeligro : MonoBehaviour
{
    void OnTriggerStay(Collider otro)
    {
        if(otro.GetComponentInParent<EcoBotInventario>()!=null && GameManager.Instance!=null)
            GameManager.Instance.RecibirDano(1);
    }
}
