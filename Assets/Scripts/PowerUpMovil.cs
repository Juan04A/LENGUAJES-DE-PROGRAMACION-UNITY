using UnityEngine;

public class PowerUpMovil : MonoBehaviour
{
    public float velocidad = 2f;
    public float gravedad = 20f;
    public float alturaSalida = 1f;
    public float tiempoSalida = 0.5f;
    public LayerMask groundLayer;
    public float limiteCaida = -20f;

    private float direccion = 1f;
    private float velocidadY = 0f;
    private float tiempo = 0f;
    private bool saliendo = true;
    private Vector3 inicio;
    private Vector2 mitad;

    void Start()
    {
        inicio = transform.position;
        mitad = GetComponent<Collider2D>().bounds.extents;
    }

    void Update()
    {
        if (saliendo)
        {
            tiempo += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempo / tiempoSalida);
            transform.position = inicio + Vector3.up * alturaSalida * progreso;

            if (progreso >= 1f)
                saliendo = false;

            return;
        }

        Vector2 pos = transform.position;

        if (Physics2D.Raycast(pos, Vector2.right * direccion, mitad.x + 0.05f, groundLayer))
            direccion = -direccion;

        velocidadY -= gravedad * Time.deltaTime;
        float bajada = Mathf.Max(0f, -velocidadY * Time.deltaTime);
        RaycastHit2D suelo = Physics2D.Raycast(pos, Vector2.down, mitad.y + bajada + 0.02f, groundLayer);

        if (suelo && velocidadY <= 0f)
        {
            velocidadY = 0f;
            pos.y = suelo.point.y + mitad.y;
        }
        else
        {
            pos.y += velocidadY * Time.deltaTime;
        }

        pos.x += direccion * velocidad * Time.deltaTime;
        transform.position = pos;

        if (pos.y < limiteCaida)
            Destroy(gameObject);
    }
}