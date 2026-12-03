using UnityEngine;
using System.Collections;

public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;
    public float tiempoInvulnerable = 1f;
    public float tiempoDolor = 0.3f;
    public Vector2 fuerzaEmpujon = new Vector2(5f, 8f);
    public AudioClip sonidoDanio;
    [Range(0f, 1f)] public float volumenDanio = 0.7f;

    private bool invulnerable = false;
    private SpriteRenderer sprite;
    private PlayerMovement movimiento;
    private Animator animator;
    private AudioSource audioSource;

    void Start()
    {
        vidaActual = vidaMaxima;
        sprite = GetComponent<SpriteRenderer>();
        movimiento = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        Debug.Log("Vida inicial: " + vidaActual);
    }

    public void Curar(int cantidad)
    {
        vidaActual = Mathf.Min(vidaActual + cantidad, vidaMaxima);
        Debug.Log("Curado +" + cantidad + " | Vida: " + vidaActual);
    }

    public void RecibirDanio(int cantidad, Vector2 origen, bool empujar, AudioClip sonido = null)
    {
        if (invulnerable || vidaActual <= 0) return;

        vidaActual -= cantidad;
        if (vidaActual < 0) vidaActual = 0;
        Debug.Log("Daño -" + cantidad + " | Vida: " + vidaActual);

        AudioClip sonidoAUsar = sonido != null ? sonido : sonidoDanio;
        if (sonidoAUsar != null && audioSource != null)
            audioSource.PlayOneShot(sonidoAUsar, volumenDanio);

        if (vidaActual <= 0)
        {
            Debug.Log("Game Over");
            GameManager.Instance.GameOver();
        }
        else
        {
            if (empujar)
            {
                float direccion = transform.position.x < origen.x ? -1f : 1f;
                movimiento.Empujar(new Vector2(fuerzaEmpujon.x * direccion, fuerzaEmpujon.y));
            }
            StartCoroutine(Invulnerabilidad());
            StartCoroutine(PoseDolor());
        }
    }

    IEnumerator Invulnerabilidad()
    {
        invulnerable = true;
        float tiempo = 0f;

        while (tiempo < tiempoInvulnerable)
        {
            sprite.enabled = !sprite.enabled;
            yield return new WaitForSeconds(0.1f);
            tiempo += 0.1f;
        }

        sprite.enabled = true;
        invulnerable = false;
    }

    IEnumerator PoseDolor()
    {
        animator.SetBool("isHurt", true);
        yield return new WaitForSeconds(tiempoDolor);
        animator.SetBool("isHurt", false);
    }
}