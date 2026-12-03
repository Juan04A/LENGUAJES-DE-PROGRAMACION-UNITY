using UnityEngine;

public class ObjetivoCamara : MonoBehaviour
{
    public Transform jugador;
    public PlayerMovement movimiento;
    public float velocidadVertical = 4f;
    public float velocidadCaida = 12f;
    public float adelantoCaida = 3f;
    public float margenArriba = 5f;
    public float margenAbajo = 0.5f;
    public float umbralPlataforma = 4f;

    private float alturaSuelo;

    void Start()
    {
        alturaSuelo = jugador.position.y;
        transform.position = jugador.position;
    }

    void LateUpdate()
    {
        float y = jugador.position.y;
        bool enSuelo = movimiento.EstaEnSuelo;

        if (enSuelo && (y < alturaSuelo - margenAbajo || y > alturaSuelo + umbralPlataforma))
            alturaSuelo = y;

        bool cayendo = !enSuelo && y < alturaSuelo - margenAbajo;
        bool subioMucho = y > alturaSuelo + margenArriba;

        float destino;
        float velocidad;

        if (cayendo)
        {
            destino = y - adelantoCaida;
            velocidad = velocidadCaida;
        }
        else if (subioMucho)
        {
            destino = y;
            velocidad = velocidadVertical;
        }
        else
        {
            destino = alturaSuelo;
            velocidad = velocidadVertical;
        }

        float nuevaY = Mathf.Lerp(transform.position.y, destino, velocidad * Time.deltaTime);
        transform.position = new Vector3(jugador.position.x, nuevaY, 0f);
    }
}