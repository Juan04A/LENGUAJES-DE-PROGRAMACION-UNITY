using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
        Debug.Log("Vida inicial: " + vidaActual);
    }

    public void Curar(int cantidad)
    {
        vidaActual = Mathf.Min(vidaActual + cantidad, vidaMaxima);
        Debug.Log("Curado +" + cantidad + " | Vida: " + vidaActual);
    }

    public void RecibirDanio(int cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual < 0) vidaActual = 0;
        Debug.Log("Daño -" + cantidad + " | Vida: " + vidaActual);

        if (vidaActual <= 0)
        {
            Debug.Log("Game Over");
        }
    }
}