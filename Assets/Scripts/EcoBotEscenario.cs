using UnityEngine;
using UnityEngine.AI;
using TMPro;

// Ajustes del escenario según la dificultad: etiquetas, tacho de metal, cantidad de residuos,
// zombis de basura y derrames peligrosos.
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
        Vector3 centro=jugador!=null ? jugador.transform.position : Vector3.zero;

        BasuraItem[] residuos=LimitarResiduos(centro);
        PrepararZombis(centro,residuos);
        CrearManchas(residuos);
    }

    // Deja solo los residuos más cercanos al jugador. Así en Fácil el mapa "se achica".
    static BasuraItem[] LimitarResiduos(Vector3 centro)
    {
        BasuraItem[] todos=Object.FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
        int limite=Dificultad.Residuos;
        if(todos.Length<=limite) return todos;
        System.Array.Sort(todos,(a,b)=>Vector3.Distance(a.transform.position,centro).CompareTo(Vector3.Distance(b.transform.position,centro)));
        for(int i=limite;i<todos.Length;i++)
        {
            todos[i].gameObject.SetActive(false); // se desactiva ya, para que el GameManager no lo cuente
            Object.Destroy(todos[i].gameObject);
        }
        return Object.FindObjectsByType<BasuraItem>(FindObjectsSortMode.None);
    }

    // Ajusta la cantidad de zombis: apaga los que sobran (los más lejanos) o clona los que faltan.
    static void PrepararZombis(Vector3 centro,BasuraItem[] residuos)
    {
        EnemigoIA[] zombis=Object.FindObjectsByType<EnemigoIA>(FindObjectsSortMode.None);
        if(zombis.Length==0) return;
        System.Array.Sort(zombis,(a,b)=>Vector3.Distance(a.transform.position,centro).CompareTo(Vector3.Distance(b.transform.position,centro)));
        int deseados=Dificultad.Zombis;
        for(int i=deseados;i<zombis.Length;i++) zombis[i].gameObject.SetActive(false);
        int extras=0;
        for(int intento=0; zombis.Length+extras<deseados && intento<30 && residuos.Length>0; intento++)
        {
            // Los zombis extra nacen cerca de algún residuo, sobre el NavMesh.
            BasuraItem cerca=residuos[Random.Range(0,residuos.Length)];
            Vector3 punto=cerca.transform.position+new Vector3(Random.Range(-4f,4f),0,Random.Range(-4f,4f));
            NavMeshHit hit;
            if(!NavMesh.SamplePosition(punto,out hit,4f,NavMesh.AllAreas)) continue;
            if(Vector3.Distance(hit.position,centro)<10f) continue; // no aparecen encima del jugador
            EnemigoIA modelo=zombis[extras%zombis.Length];
            GameObject nuevo=Object.Instantiate(modelo.gameObject,hit.position,Quaternion.identity);
            nuevo.name="Zombi extra "+(extras+1); nuevo.SetActive(true);
            NavMeshAgent agente=nuevo.GetComponent<NavMeshAgent>();
            if(agente!=null) agente.Warp(hit.position);
            extras++;
        }
    }

    // Manchas claramente señalizadas. Se colocan a un lado de los residuos, no sobre ellos.
    // Primera pasada: junto a los residuos orgánicos. Segunda pasada: junto a los demás, si faltan manchas.
    static void CrearManchas(BasuraItem[] residuos)
    {
        int cantidad=Dificultad.Manchas;
        int numero=0;
        for(int pasada=0; pasada<2 && numero<cantidad; pasada++)
        {
            foreach(BasuraItem item in residuos)
            {
                if(numero>=cantidad) break;
                bool organico=item.tipoResiduo=="Organico";
                if(organico!=(pasada==0)) continue;
                Vector3 lado=pasada==0 ? Vector3.right : Vector3.left;
                if(CrearMancha(item.transform.position+lado*2.5f,numero+1)) numero++;
            }
        }
    }

    static bool CrearMancha(Vector3 centro,int numero)
    {
        RaycastHit suelo;
        if(!Physics.Raycast(centro+Vector3.up*6,Vector3.down,out suelo,14,~0,QueryTriggerInteraction.Ignore)) return false;
        centro.y=suelo.point.y+.035f;
        float tamano=Dificultad.TamanoMancha;
        GameObject mancha=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mancha.name="Derrame peligroso "+numero; mancha.transform.position=centro; mancha.transform.localScale=new Vector3(tamano,.025f,tamano);
        mancha.GetComponent<Collider>().enabled=false; Object.Destroy(mancha.GetComponent<Collider>());
        Shader shader=Shader.Find("Universal Render Pipeline/Lit"); if(shader==null)shader=Shader.Find("Standard");
        var mat=new Material(shader); mat.color=new Color(.55f,.15f,.55f); mancha.GetComponent<Renderer>().material=mat;
        var zona=new GameObject("Zona de dano"); zona.transform.position=centro; zona.transform.SetParent(mancha.transform,true);
        var trigger=zona.AddComponent<BoxCollider>(); trigger.isTrigger=true; trigger.size=new Vector3(tamano*.84f,.8f,tamano*.84f); trigger.center=Vector3.up*.4f;
        var rb=zona.AddComponent<Rigidbody>(); rb.isKinematic=true; rb.useGravity=false; zona.AddComponent<EcoBotPeligro>();
        var rotulo=new GameObject("Aviso peligro"); rotulo.transform.SetParent(zona.transform,false); rotulo.transform.localPosition=new Vector3(0,1,0);
        var txt=rotulo.AddComponent<TextMeshPro>(); txt.text="¡PELIGRO!"; txt.fontSize=3; txt.color=Color.yellow; txt.alignment=TextAlignmentOptions.Center;
        txt.rectTransform.sizeDelta=new Vector2(3,.7f); rotulo.AddComponent<MirarCamara>();
        if(Dificultad.ManchasSeMueven)
        {
            // Las manchas pares se mueven hacia adelante/atrás y las impares de lado a lado.
            Vector3 eje=numero%2==0 ? Vector3.forward : Vector3.right;
            mancha.AddComponent<MovimientoPeligro>().Configurar(eje,1.8f,.9f+numero*.15f,numero);
        }
        return true;
    }
}
