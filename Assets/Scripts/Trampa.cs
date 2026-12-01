using UnityEngine;

public class Trampa : MonoBehaviour
{
    public int danio = 25;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<VidaJugador>().RecibirDanio(danio);
        }
    }
}