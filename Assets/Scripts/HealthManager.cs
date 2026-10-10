using UnityEngine;
// Compatibilidad con objetos antiguos: todos los daños pasan al mismo controlador.
public class HealthManager : MonoBehaviour
{
    public int maxHealth=3;
    public int currentHealth { get { return GameManager.Instance != null ? GameManager.Instance.Vidas : maxHealth; } }
    public GameObject[] hearts;
    public void TakeDamage(int damage) { if (GameManager.Instance != null) GameManager.Instance.RecibirDano(damage); }
}
