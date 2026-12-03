using UnityEngine;

public class Trampa : MonoBehaviour
{
    public int danio = 25;
    public bool empuja = true;
    public AudioClip sonidoEntrar;
    [Range(0f, 1f)] public float volumenSonido = 0.5f;
    public AudioClip sonidoDanio;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && sonidoEntrar != null)
        {
            AudioSource.PlayClipAtPoint(sonidoEntrar, Camera.main.transform.position, volumenSonido);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<VidaJugador>().RecibirDanio(danio, transform.position, empuja, sonidoDanio);
        }
    }
}