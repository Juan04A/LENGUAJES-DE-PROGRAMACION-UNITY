using UnityEngine;
using UnityEngine.UI;

public class BarraCorazones : MonoBehaviour
{
    public VidaJugador jugador;
    public Image[] corazones;
    public Sprite corazonLleno;
    public Sprite corazonMedio;
    public Sprite corazonVacio;

    void Update()
    {
        float vidaPorCorazon = (float)jugador.vidaMaxima / corazones.Length;

        for (int i = 0; i < corazones.Length; i++)
        {
            float vidaEnEste = jugador.vidaActual - i * vidaPorCorazon;

            if (vidaEnEste >= vidaPorCorazon)
                corazones[i].sprite = corazonLleno;
            else if (vidaEnEste > 0)
                corazones[i].sprite = corazonMedio;
            else
                corazones[i].sprite = corazonVacio;
        }
    }
}