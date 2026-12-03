using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float velocidadCorrer = 8f;
    public KeyCode teclaCorrer = KeyCode.LeftShift;
    public float aceleracion = 30f;
    public float aceleracionCorrer = 6f;
    public float desaceleracion = 25f;
    public float frenado = 50f;
    public float velocidadVictoria = 2.5f;
    public float jumpForce = 7f;
    public float corteSalto = 0.5f;
    public float gravedadCaida = 4f;
    public float tiempoCoyote = 0.1f;
    public float tiempoBuffer = 0.1f;
    public float tiempoEmpujon = 0.3f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    public AudioSource audioSource;
    public AudioClip jumpSound;

    public bool EstaEnSuelo => isGrounded;

    private Rigidbody2D rb;
    private Animator animator;
    private float moveInput;
    private bool isGrounded;
    private bool corriendo;
    private float gravedadNormal;
    private float contadorCoyote;
    private float contadorBuffer;
    private float contadorEmpujon;
    private bool modoVictoria = false;
    private float inputAutomatico = 0f;

    private float VelocidadActual
    {
        get
        {
            if (modoVictoria) return velocidadVictoria;
            if (corriendo) return velocidadCorrer;
            return speed;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        gravedadNormal = rb.gravityScale;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        contadorEmpujon -= Time.deltaTime;

        if (modoVictoria)
            moveInput = inputAutomatico;
        else
            moveInput = Input.GetAxisRaw("Horizontal");

        corriendo = !modoVictoria && Input.GetKey(teclaCorrer);

        if (moveInput > 0)
            transform.localScale = new Vector3(2, 2, 2);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-2, 2, 2);

        bool tocandoSuelo = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        isGrounded = tocandoSuelo && rb.linearVelocity.y <= 0.1f;

        if (isGrounded)
            contadorCoyote = tiempoCoyote;
        else
            contadorCoyote -= Time.deltaTime;

        if (!modoVictoria && Input.GetButtonDown("Jump"))
            contadorBuffer = tiempoBuffer;
        else
            contadorBuffer -= Time.deltaTime;

        if (contadorBuffer > 0 && contadorCoyote > 0 && contadorEmpujon <= 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            audioSource.PlayOneShot(jumpSound);
            contadorBuffer = 0;
            contadorCoyote = 0;
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * corteSalto);
        }

        animator.SetBool("isJumping", !isGrounded);
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x) / speed);
    }

    void FixedUpdate()
    {
        if (contadorEmpujon <= 0)
        {
            float objetivo = moveInput * VelocidadActual;
            float actual = rb.linearVelocity.x;
            float tasa;

            if (Mathf.Abs(moveInput) < 0.01f)
                tasa = desaceleracion;
            else if (Mathf.Abs(actual) > 0.01f && Mathf.Sign(objetivo) != Mathf.Sign(actual))
                tasa = frenado;
            else if (Mathf.Abs(actual) < speed)
                tasa = aceleracion;
            else
                tasa = aceleracionCorrer;

            float nuevaX = Mathf.MoveTowards(actual, objetivo, tasa * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(nuevaX, rb.linearVelocity.y);
        }

        if (rb.linearVelocity.y < 0)
            rb.gravityScale = gravedadCaida;
        else
            rb.gravityScale = gravedadNormal;
    }

    public void Empujar(Vector2 fuerza)
    {
        rb.linearVelocity = fuerza;
        contadorEmpujon = tiempoEmpujon;
    }

    public void Rebotar(float fuerza)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);
    }

    public void CaminarAutomatico()
    {
        modoVictoria = true;
        inputAutomatico = 1f;
    }

    public void Detenerse()
    {
        modoVictoria = true;
        inputAutomatico = 0f;
    }

    public void Celebrar(bool celebrando)
    {
        animator.SetBool("isCheering", celebrando);
    }

    void OnDrawGizmos()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, 0.1f);
    }
}