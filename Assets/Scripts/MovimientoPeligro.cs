using UnityEngine;

// Mueve un derrame peligroso de un lado a otro (solo se usa en nivel Difícil).
public class MovimientoPeligro : MonoBehaviour
{
    Vector3 inicio, eje = Vector3.right;
    float distancia = 1.8f, rapidez = 1f, fase;

    public void Configurar(Vector3 direccion, float distanciaMax, float velocidad, float desfase)
    {
        inicio = transform.position; eje = direccion.normalized;
        distancia = distanciaMax; rapidez = velocidad; fase = desfase;
    }

    void Update()
    {
        // Time.time se detiene con Time.timeScale = 0, así que también se congela en pausa.
        transform.position = inicio + eje * Mathf.Sin(Time.time * rapidez + fase) * distancia;
    }
}
