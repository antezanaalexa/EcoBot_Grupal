using UnityEngine;
using UnityEngine.AI;
// Se conserva para enemigos que se agreguen después. No se introduce combate en la misión de reciclaje.
public class EnemigoIA : MonoBehaviour
{
    public Transform jugador;
    public float rangoDeteccion=8f, cooldownAtaque=2f;
    NavMeshAgent agent;
    float siguienteAtaque;
    void Start() { agent=GetComponent<NavMeshAgent>(); }
    void Update()
    {
        if (agent == null || !agent.isOnNavMesh || jugador == null) return;
        if (GameManager.Instance == null || !GameManager.Instance.EnJuego) { agent.ResetPath(); return; }
        if (Vector3.Distance(transform.position,jugador.position)<=rangoDeteccion) agent.SetDestination(jugador.position);
        else agent.ResetPath();
    }
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || Time.time<siguienteAtaque) return;
        siguienteAtaque=Time.time+cooldownAtaque;
        if (GameManager.Instance != null) GameManager.Instance.RecibirDano(1);
    }
}
