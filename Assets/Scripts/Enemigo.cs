using UnityEngine;

public class Enemigo : MonoBehaviour
{
    public float velocidad = 1.5f;
    public int danio = 1;
    public int puntos = 50;
    public LayerMask groundLayer;
    public float distanciaPared = 0.6f;
    public float distanciaBorde = 0.5f;
    public float alturaBorde = 1f;
    public bool spriteMiraDerecha = false;
    public float fuerzaRebote = 10f;
    public AudioClip sonidoGolpe;
    public AudioClip sonidoAplastar;
    [Range(0f, 1f)] public float volumenAplastar = 0.6f;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Collider2D col;
    private float direccion = -1f;
    private bool muerto = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (muerto) return;

        Vector2 posicion = transform.position;
        bool enSuelo = Physics2D.Raycast(posicion, Vector2.down, alturaBorde, groundLayer);
        bool hayPared = Physics2D.Raycast(posicion, Vector2.right * direccion, distanciaPared, groundLayer);
        Vector2 puntoBorde = posicion + Vector2.right * direccion * distanciaBorde;
        bool haySueloAdelante = Physics2D.Raycast(puntoBorde, Vector2.down, alturaBorde, groundLayer);

        if (hayPared || (enSuelo && !haySueloAdelante))
            direccion = -direccion;

        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocity.y);
        sprite.flipX = (direccion > 0) != spriteMiraDerecha;
    }

    void OnCollisionEnter2D(Collision2D choque)
    {
        RevisarChoque(choque);
    }

    void OnCollisionStay2D(Collision2D choque)
    {
        RevisarChoque(choque);
    }

    void RevisarChoque(Collision2D choque)
    {
        if (muerto) return;

        if (choque.gameObject.GetComponent<Enemigo>() != null)
        {
            direccion = transform.position.x < choque.transform.position.x ? -1f : 1f;
            return;
        }

        if (!choque.gameObject.CompareTag("Player")) return;

        float piesJugador = choque.collider.bounds.min.y;
        float centroEnemigo = col.bounds.center.y;

        if (piesJugador > centroEnemigo)
        {
            choque.gameObject.GetComponent<PlayerMovement>().Rebotar(fuerzaRebote);
            Morir();
        }
        else
        {
            choque.gameObject.GetComponent<VidaJugador>().RecibirDanio(danio, transform.position, true, sonidoGolpe);
        }
    }

    void Morir()
    {
        muerto = true;
        col.enabled = false;
        rb.simulated = false;

        GameManager.Instance.AddScore(puntos);

        if (sonidoAplastar != null)
            AudioSource.PlayClipAtPoint(sonidoAplastar, Camera.main.transform.position, volumenAplastar);

        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.4f, 1f);
        transform.position += Vector3.down * 0.3f;
        Destroy(gameObject, 0.3f);
    }

    void OnDrawGizmos()
    {
        float dir = Application.isPlaying ? direccion : -1f;
        Vector3 puntoBorde = transform.position + Vector3.right * dir * distanciaBorde;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * dir * distanciaPared);
        Gizmos.DrawLine(puntoBorde, puntoBorde + Vector3.down * alturaBorde);
    }
}