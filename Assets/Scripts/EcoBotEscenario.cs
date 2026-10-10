using UnityEngine;
using TMPro;

// Ajustes pequeños del escenario: etiquetas, tacho de metal y peligros visibles.
public class EcoBotEscenario : MonoBehaviour
{
    public static void Preparar()
    {
        CanecaReciclaje[] tachos=Object.FindObjectsByType<CanecaReciclaje>(FindObjectsSortMode.None);
        CanecaReciclaje baseMetal=null;
        foreach(CanecaReciclaje tacho in tachos)
        {
            tacho.tipoPermitido=tacho.tipoPermitido.Trim();
            tacho.nombreCaneca="Tacho de "+tacho.tipoPermitido;
            foreach(TMP_Text texto in tacho.GetComponentsInChildren<TMP_Text>()) texto.text=tacho.tipoPermitido.ToUpper();
            if(tacho.tipoPermitido=="Vidrio") baseMetal=tacho;
        }
        if(baseMetal!=null)
        {
            GameObject nuevo=Object.Instantiate(baseMetal.gameObject,baseMetal.transform.position+Vector3.forward*1.7f,baseMetal.transform.rotation);
            nuevo.name="Caneca_Metal";
            var metal=nuevo.GetComponent<CanecaReciclaje>(); metal.tipoPermitido="Metal"; metal.nombreCaneca="Tacho de Metal";
            foreach(TMP_Text texto in nuevo.GetComponentsInChildren<TMP_Text>()) texto.text="METAL";
        }
        EcoBotInventario jugador=Object.FindFirstObjectByType<EcoBotInventario>();
        if(jugador!=null) jugador.gameObject.AddComponent<EcoBotSeguridad>();
        BasuraItem[] residuos=Object.FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
        // Tres manchas claramente señalizadas. Se colocan a un lado de los residuos, no sobre ellos.
        int numero=0;
        foreach(BasuraItem item in residuos)
        {
            if(item.tipoResiduo!="Organico" || numero>=3) continue;
            Vector3 centro=item.transform.position+Vector3.right*2.5f;
            RaycastHit suelo;
            if(!Physics.Raycast(centro+Vector3.up*6,Vector3.down,out suelo,14,~0,QueryTriggerInteraction.Ignore)) continue;
            centro.y=suelo.point.y+.035f;
            GameObject mancha=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mancha.name="Derrame peligroso "+(++numero); mancha.transform.position=centro; mancha.transform.localScale=new Vector3(1.6f,.025f,1.6f);
            mancha.GetComponent<Collider>().enabled=false; Object.Destroy(mancha.GetComponent<Collider>());
            Shader shader=Shader.Find("Universal Render Pipeline/Lit"); if(shader==null)shader=Shader.Find("Standard");
            var mat=new Material(shader); mat.color=new Color(.55f,.15f,.55f); mancha.GetComponent<Renderer>().material=mat;
            var zona=new GameObject("Zona de dano"); zona.transform.position=centro; zona.transform.SetParent(mancha.transform,true);
            var trigger=zona.AddComponent<BoxCollider>(); trigger.isTrigger=true; trigger.size=new Vector3(1.35f,.8f,1.35f); trigger.center=Vector3.up*.4f;
            var rb=zona.AddComponent<Rigidbody>(); rb.isKinematic=true; rb.useGravity=false; zona.AddComponent<EcoBotPeligro>();
            var rotulo=new GameObject("Aviso peligro"); rotulo.transform.SetParent(zona.transform,false); rotulo.transform.localPosition=new Vector3(0,1,0);
            var txt=rotulo.AddComponent<TextMeshPro>(); txt.text="¡PELIGRO!"; txt.fontSize=3; txt.color=Color.yellow; txt.alignment=TextAlignmentOptions.Center;
            txt.rectTransform.sizeDelta=new Vector2(3,.7f); rotulo.AddComponent<MirarCamara>();
        }
    }
}
