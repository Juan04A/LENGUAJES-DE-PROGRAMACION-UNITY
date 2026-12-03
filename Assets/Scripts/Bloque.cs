using UnityEngine;
using System.Collections;

public class Bloque : MonoBehaviour
{
    public enum TipoBloque { Sorpresa, Ladrillo }

    public TipoBloque tipo = TipoBloque.Sorpresa;
    public GameObject premio;
    public Sprite spriteUsado;
    public AudioClip sonidoPremio;
    public AudioClip sonidoGolpe;
    public AudioClip sonidoRomper;
    [Range(0f, 1f)] public float volumen = 0.7f;
    public float alturaRebote = 0.25f;
    public float duracionRebote = 0.15f;

    private bool usado = false;
    private SpriteRenderer sprite;
    private Collider2D col;
    private Vector3 posicionInicial;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        posicionInicial = transform.position;
    }

    void OnCollisionEnter2D(Collision2D choque)
    {
        if (!choque.gameObject.CompareTag("Player")) return;

        Bounds jugador = choque.collider.bounds;
        Bounds bloque = col.bounds;

        bool desdeAbajo = jugador.max.y <= bloque.min.y + 0.1f;
        bool centrado = jugador.center.x > bloque.min.x && jugador.center.x < bloque.max.x;

        if (desdeAbajo && centrado)
            Golpear();
    }

    void Golpear()
    {
        if (tipo == TipoBloque.Ladrillo)
        {
            Sonar(sonidoRomper);
            Destroy(gameObject);
            return;
        }

        if (usado)
        {
            Sonar(sonidoGolpe);
            return;
        }

        usado = true;
        sprite.sprite = spriteUsado;
        Sonar(sonidoPremio);
        StartCoroutine(Rebotar());

        if (premio != null)
            Instantiate(premio, posicionInicial, Quaternion.identity);
    }

    void Sonar(AudioClip clip)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volumen);
    }

    IEnumerator Rebotar()
    {
        float tiempo = 0f;

        while (tiempo < duracionRebote)
        {
            tiempo += Time.deltaTime;
            float altura = Mathf.Sin(tiempo / duracionRebote * Mathf.PI) * alturaRebote;
            transform.position = posicionInicial + Vector3.up * altura;
            yield return null;
        }

        transform.position = posicionInicial;
    }
}