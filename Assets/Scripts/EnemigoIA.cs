using UnityEngine;
using UnityEngine.AI;

// Zombi de basura. Patrulla cerca de donde nació y persigue al robot si se acerca.
// La velocidad y el rango de detección dependen de la dificultad.
public class EnemigoIA : MonoBehaviour
{
    public Transform jugador;
    public float rangoDeteccion=8f, cooldownAtaque=2f;
    NavMeshAgent agent;
    float siguienteAtaque, siguienteVagar;
    Vector3 origen;

    void Start()
    {
        agent=GetComponent<NavMeshAgent>();
        origen=transform.position;
        rangoDeteccion=Dificultad.RangoZombi;
        if(agent!=null) agent.speed=Dificultad.VelocidadZombi;
        if(jugador==null)
        {
            EcoBotInventario robot=FindFirstObjectByType<EcoBotInventario>();
            if(robot!=null) jugador=robot.transform;
        }
    }
    void Update()
    {
        if (agent == null || !agent.isOnNavMesh || jugador == null) return;
        if (GameManager.Instance == null || !GameManager.Instance.EnJuego) { agent.ResetPath(); return; }
        float distancia=Vector3.Distance(transform.position,jugador.position);
        if (distancia<=rangoDeteccion)
        {
            agent.speed=Dificultad.VelocidadZombi;
            agent.SetDestination(jugador.position);
        }
        else
        {
            // Sin ver al robot, camina despacio por la zona.
            agent.speed=Dificultad.VelocidadZombi*.4f;
            if (Time.time>=siguienteVagar && (!agent.hasPath || agent.remainingDistance<.5f)) Vagar();
        }
    }
    void Vagar()
    {
        siguienteVagar=Time.time+Random.Range(2f,5f);
        Vector3 punto=origen+Random.insideUnitSphere*5f; punto.y=origen.y;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(punto,out hit,3f,NavMesh.AllAreas)) agent.SetDestination(hit.position);
    }
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || Time.time<siguienteAtaque) return;
        siguienteAtaque=Time.time+cooldownAtaque;
        if (GameManager.Instance != null) GameManager.Instance.RecibirDano(1);
    }
}
