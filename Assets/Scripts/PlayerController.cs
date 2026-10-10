using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterController controller;
    public Transform camara;

    [Header("Ajustes de Movimiento")]
    public float velocidadCaminar = 6f;
    public float velocidadCorrer = 10f;
    public float tiempoSuavizadoRotacion = 0.1f;
    private float velocidadRotacionDeseada;

    [Header("Salto y Gravedad")]
    public float fuerzaSalto = 1.5f;
    public float gravedad = -19.62f;
    private Vector3 velocidadVertical;

    [Header("Conexión con Inventario y UI")]
    public EcoBotInventario inventario;
    public GameObject[] corazonesUI;   // Arrastra aquí los 3 corazones
    public GameObject panelInventarioUI; // Arrastra aquí el panel que contiene los 3 slots de abajo
    public KeyCode teclaInventario = KeyCode.I; // Tecla para abrir y cerrar el inventario

    private Animator anim;
    private bool estaMuerto = false;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();

        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;

        if (inventario == null)
            inventario = GetComponent<EcoBotInventario>();

        ActualizarCorazonesUI();

        // El inventario inicia oculto
        if (panelInventarioUI != null)
        {
            panelInventarioUI.SetActive(false);
        }
    }

    void Update()
    {
        if (estaMuerto || controller == null || (GameManager.Instance != null && !GameManager.Instance.EnJuego)) return;

        // Abrir / Cerrar el inventario
        if (Input.GetKeyDown(teclaInventario))
        {
            ToggleInventario();
        }

        // Movimiento y Física
        if (controller.isGrounded && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f;
            if (anim != null) anim.SetBool("isJumping", false);
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            velocidadVertical.y = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
            if (anim != null) anim.SetBool("isJumping", true);
        }

        velocidadVertical.y += gravedad * Time.deltaTime;
        controller.Move(velocidadVertical * Time.deltaTime);

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direccion = new Vector3(horizontal, 0f, vertical).normalized;

        bool estaMoviendose = direccion.magnitude >= 0.1f;
        bool estaCorriendo = estaMoviendose && Input.GetKey(KeyCode.LeftShift);

        if (anim != null)
        {
            anim.SetBool("isWalking", estaMoviendose);
            anim.SetBool("isRunning", estaCorriendo);
        }

        if (estaMoviendose && camara != null)
        {
            float anguloObjetivo = Mathf.Atan2(direccion.x, direccion.z) * Mathf.Rad2Deg + camara.eulerAngles.y;
            float angulo = Mathf.SmoothDampAngle(transform.eulerAngles.y, anguloObjetivo, ref velocidadRotacionDeseada, tiempoSuavizadoRotacion);

            transform.rotation = Quaternion.Euler(0f, angulo, 0f);

            float velocidadActual = estaCorriendo ? velocidadCorrer : velocidadCaminar;
            Vector3 direccionMovimiento = Quaternion.Euler(0f, anguloObjetivo, 0f) * Vector3.forward;
            controller.Move(direccionMovimiento.normalized * velocidadActual * Time.deltaTime);
        }
    }

    // Método para abrir y cerrar el inventario al pulsar la tecla o clic en un botón de mochila
    public void ToggleInventario()
    {
        if (panelInventarioUI != null)
        {
            bool estadoActual = panelInventarioUI.activeSelf;
            panelInventarioUI.SetActive(!estadoActual);
        }
    }


    public void RecibirDano(int cantidad)
    { if (GameManager.Instance != null) GameManager.Instance.RecibirDano(cantidad); }
    public void ActualizarCorazonesUI() { }
    public void Morir() { if (GameManager.Instance != null) GameManager.Instance.Finalizar(false); }
}
