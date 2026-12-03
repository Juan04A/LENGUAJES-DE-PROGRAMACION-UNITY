using UnityEngine;

public class ObjetivoCamara : MonoBehaviour
{
    public Transform jugador;
    public PlayerMovement movimiento;
    public float velocidadVertical = 4f;
    public float margenArriba = 3.5f;
    public float margenAbajo = 0.5f;
    public float umbralPlataforma = 3f;

    private float alturaObjetivo;

    void Start()
    {
        alturaObjetivo = jugador.position.y;
        transform.position = jugador.position;
    }

    void LateUpdate()
    {
        float y = jugador.position.y;

        if ((movimiento.EstaEnSuelo && Mathf.Abs(y - alturaObjetivo) > umbralPlataforma) || y > alturaObjetivo + margenArriba || y < alturaObjetivo - margenAbajo)
        {
            alturaObjetivo = y;
        }

        float nuevaY = Mathf.Lerp(transform.position.y, alturaObjetivo, velocidadVertical * Time.deltaTime);
        transform.position = new Vector3(jugador.position.x, nuevaY, 0f);
    }
}