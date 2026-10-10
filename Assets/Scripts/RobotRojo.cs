using UnityEngine;
// Modelo original formado por piezas 3D. Sus articulaciones se animan con rotaciones sencillas.
public class RobotRojo : MonoBehaviour
{
    Transform cuerpo, brazoIzq, brazoDer, piernaIzq, piernaDer;
    Vector3 anterior;
    float fase, recogida;
    Material rojo, oscuro, blanco, brillo, metal;
    void Start()
    {
        // El modelo anterior se conserva oculto para poder restaurarlo.
        foreach(Renderer r in GetComponentsInChildren<Renderer>()) r.enabled=false;
        foreach(Animator a in GetComponentsInChildren<Animator>()) a.enabled=false;
        rojo=Material("Carcasa coral",new Color(.83f,.12f,.12f),.3f);
        oscuro=Material("Articulaciones",new Color(.045f,.06f,.075f),.15f);
        blanco=Material("Ojos",new Color(.96f,.94f,.85f),.1f);
        brillo=Material("Indicadores",new Color(.25f,.9f,.7f),.25f);
        metal=Material("Metal",new Color(.42f,.48f,.51f),.65f);
        cuerpo=new GameObject("RobotRojo_Modelo").transform; cuerpo.SetParent(transform,false);
        Pieza("Torso",cuerpo,PrimitiveType.Sphere,new Vector3(0,.87f,0),new Vector3(.68f,.65f,.48f),rojo);
        Pieza("Panel pecho",cuerpo,PrimitiveType.Sphere,new Vector3(0,.9f,.225f),new Vector3(.35f,.29f,.08f),oscuro);
        Pieza("Luz energia",cuerpo,PrimitiveType.Sphere,new Vector3(0,.92f,.269f),new Vector3(.16f,.16f,.04f),brillo);
        Pieza("Cuello",cuerpo,PrimitiveType.Cylinder,new Vector3(0,1.16f,0),new Vector3(.19f,.09f,.19f),metal);
        Pieza("Cabeza",cuerpo,PrimitiveType.Sphere,new Vector3(0,1.49f,.01f),new Vector3(.93f,.77f,.67f),rojo);
        Pieza("Visor",cuerpo,PrimitiveType.Sphere,new Vector3(0,1.48f,.28f),new Vector3(.73f,.53f,.17f),oscuro);
        for(int lado=-1;lado<=1;lado+=2)
        {
            Pieza("Ojo",cuerpo,PrimitiveType.Sphere,new Vector3(lado*.18f,1.52f,.365f),new Vector3(.255f,.3f,.1f),blanco);
            Pieza("Pupila",cuerpo,PrimitiveType.Sphere,new Vector3(lado*.18f,1.52f,.414f),new Vector3(.12f,.16f,.035f),oscuro);
            Pieza("Reflejo",cuerpo,PrimitiveType.Sphere,new Vector3(lado*.18f-.023f,1.566f,.432f),new Vector3(.04f,.05f,.014f),blanco);
            Pieza("Oreja",cuerpo,PrimitiveType.Sphere,new Vector3(lado*.46f,1.47f,0),new Vector3(.16f,.25f,.27f),metal);
            Pieza("Antena",cuerpo,PrimitiveType.Cylinder,new Vector3(lado*.27f,1.94f,0),new Vector3(.035f,.14f,.035f),metal);
            Pieza("Punta antena",cuerpo,PrimitiveType.Sphere,new Vector3(lado*.27f,2.075f,0),new Vector3(.095f,.095f,.095f),rojo);
        }
        Pieza("Sonrisa",cuerpo,PrimitiveType.Sphere,new Vector3(0,1.33f,.375f),new Vector3(.14f,.035f,.024f),blanco);
        Pieza("Mochila recolectora",cuerpo,PrimitiveType.Cube,new Vector3(0,.93f,-.32f),new Vector3(.48f,.5f,.3f),metal);
        Pieza("Luz mochila",cuerpo,PrimitiveType.Cube,new Vector3(0,.93f,-.475f),new Vector3(.3f,.08f,.025f),brillo);
        brazoIzq=Brazo(-1); brazoDer=Brazo(1); piernaIzq=Pierna(-1); piernaDer=Pierna(1);
        anterior=transform.position;
    }
    Material Material(string nombre,Color color,float metalico)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit"); if(shader==null) shader=Shader.Find("Standard");
        var mat=new Material(shader); mat.name=nombre; mat.color=color;
        if(mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic",metalico);
        if(mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness",.45f);
        return mat;
    }
    Transform Pieza(string nombre,Transform padre,PrimitiveType tipo,Vector3 pos,Vector3 escala,Material mat)
    {
        GameObject obj=GameObject.CreatePrimitive(tipo); obj.name=nombre; obj.transform.SetParent(padre,false);
        obj.transform.localPosition=pos; obj.transform.localScale=escala; obj.GetComponent<Renderer>().sharedMaterial=mat;
        Collider col=obj.GetComponent<Collider>(); col.enabled=false; Destroy(col); obj.layer=gameObject.layer; return obj.transform;
    }
    Transform Articulacion(string nombre,Vector3 pos)
    { var t=new GameObject(nombre).transform; t.SetParent(cuerpo,false); t.localPosition=pos; return t; }
    Transform Brazo(int lado)
    {
        var t=Articulacion("Hombro",new Vector3(lado*.4f,1.02f,0));
        Pieza("Hombro",t,PrimitiveType.Sphere,Vector3.zero,Vector3.one*.19f,metal);
        Pieza("Brazo",t,PrimitiveType.Capsule,new Vector3(lado*.045f,-.17f,0),new Vector3(.15f,.17f,.15f),rojo);
        Pieza("Mano",t,PrimitiveType.Sphere,new Vector3(lado*.05f,-.35f,.04f),Vector3.one*.22f,rojo); return t;
    }
    Transform Pierna(int lado)
    {
        var t=Articulacion("Cadera",new Vector3(lado*.18f,.62f,0));
        Pieza("Pierna",t,PrimitiveType.Capsule,new Vector3(0,-.19f,0),new Vector3(.17f,.21f,.17f),oscuro);
        Pieza("Rodilla",t,PrimitiveType.Sphere,new Vector3(0,-.23f,.05f),Vector3.one*.19f,metal);
        Pieza("Bota",t,PrimitiveType.Sphere,new Vector3(0,-.49f,.07f),new Vector3(.3f,.23f,.4f),rojo); return t;
    }
    public void AnimarRecogida() { recogida=.55f; }
    void Update()
    {
        if(cuerpo==null) return;
        if(GameManager.Instance!=null && !GameManager.Instance.EnJuego) { anterior=transform.position; return; }
        Vector3 delta=transform.position-anterior; delta.y=0; anterior=transform.position;
        float velocidad=Time.deltaTime>0 ? delta.magnitude/Time.deltaTime : 0;
        float amplitud=velocidad>.2f ? 28f : 0;
        fase+=Time.deltaTime*(velocidad>7 ? 14:9);
        float balanceo=Mathf.Sin(fase)*amplitud;
        piernaIzq.localRotation=Quaternion.Euler(balanceo,0,0); piernaDer.localRotation=Quaternion.Euler(-balanceo,0,0);
        brazoIzq.localRotation=Quaternion.Euler(-balanceo*.65f,0,0); brazoDer.localRotation=Quaternion.Euler(balanceo*.65f,0,0);
        cuerpo.localPosition=new Vector3(0,Mathf.Sin(fase*2)*(amplitud>0?.025f:.008f),0);
        if(recogida>0)
        {
            recogida-=Time.deltaTime;
            float angulo=Mathf.Sin(Mathf.Clamp01(recogida/.55f)*Mathf.PI)*60;
            brazoDer.localRotation=Quaternion.Euler(-angulo,0,0);
            cuerpo.localRotation=Quaternion.Euler(angulo*.15f,0,0);
        }
        else cuerpo.localRotation=Quaternion.identity;
    }
    void OnDestroy()
    { foreach(Material mat in new[]{rojo,oscuro,blanco,brillo,metal}) if(mat!=null) Destroy(mat); }
}
