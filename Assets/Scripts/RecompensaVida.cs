using UnityEngine;

public class RecompensaVida : MonoBehaviour
{
    public int cantidad = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<VidaJugador>().Curar(cantidad);
            Destroy(gameObject);
        }
    }
}