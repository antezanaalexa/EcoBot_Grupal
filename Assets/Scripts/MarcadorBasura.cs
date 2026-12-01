using UnityEngine;

// Rayo de luz con una esferita flotante sobre cada residuo, para verlo desde lejos.
// Se destruye solo cuando el residuo se recoge. El color depende del tipo de residuo.
public class MarcadorBasura : MonoBehaviour
{
    BasuraItem item;
    Transform esfera;
    Vector3 basePos;

    public static MarcadorBasura Crear(BasuraItem objetivo, Color color, Transform padre)
    {
        GameObject raiz = new GameObject("Marcador " + objetivo.nombreItem);
        raiz.transform.SetParent(padre, true);
        raiz.transform.position = objetivo.transform.position;
        Material mat = CrearMaterial(color);

        GameObject rayo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rayo.name = "Rayo"; rayo.transform.SetParent(raiz.transform, true);
        rayo.transform.position = objetivo.transform.position + Vector3.up * 3.5f;
        rayo.transform.localScale = new Vector3(.12f, 3.5f, .12f); // el cilindro mide 2, así que queda de 7 m
        Preparar(rayo, mat);

        GameObject bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "Esfera"; bola.transform.SetParent(raiz.transform, true);
        bola.transform.localScale = Vector3.one * .4f;
        Preparar(bola, mat);

        MarcadorBasura m = raiz.AddComponent<MarcadorBasura>();
        m.item = objetivo; m.esfera = bola.transform; m.basePos = objetivo.transform.position;
        return m;
    }
    static Material CrearMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        Material mat = new Material(shader); mat.color = color; return mat;
    }
    static void Preparar(GameObject obj, Material mat)
    {
        Destroy(obj.GetComponent<Collider>());
        Renderer r = obj.GetComponent<Renderer>(); r.material = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
    }
    void Update()
    {
        if (item == null || !item.gameObject.activeInHierarchy) { Destroy(gameObject); return; }
        esfera.position = basePos + Vector3.up * (1.3f + Mathf.Sin(Time.time * 3f) * .15f);
    }
}
