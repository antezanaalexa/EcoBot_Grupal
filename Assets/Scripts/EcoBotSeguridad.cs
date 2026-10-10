using UnityEngine;
// Evita perder al personaje si sale del escenario y cae al vacío.
public class EcoBotSeguridad : MonoBehaviour
{
    Vector3 inicio;
    void Start() { inicio=transform.position; }
    void Update()
    {
        if(GameManager.Instance==null || !GameManager.Instance.EnJuego || transform.position.y>=inicio.y-15) return;
        CharacterController control=GetComponent<CharacterController>();
        if(control!=null)control.enabled=false;
        transform.position=inicio;
        if(control!=null)control.enabled=true;
        GameManager.Instance.RecibirDano(1);
    }
}
