using UnityEngine;

public class RecompensaVida : MonoBehaviour
{
    public int cantidad = 20;
    public AudioClip sonidoVida;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<VidaJugador>().Curar(cantidad);
            AudioSource.PlayClipAtPoint(sonidoVida, Camera.main.transform.position);   // NUEVO
            Destroy(gameObject);
        }
    }
}