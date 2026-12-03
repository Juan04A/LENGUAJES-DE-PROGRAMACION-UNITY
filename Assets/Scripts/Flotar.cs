using UnityEngine;

public class Flotar : MonoBehaviour
{
    public float altura = 0.1f;
    public float velocidad = 3f;

    private Vector3 posicionInicial;
    private float desfase;

    void Start()
    {
        posicionInicial = transform.position;
        desfase = transform.position.x;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * velocidad + desfase) * altura;
        transform.position = posicionInicial + new Vector3(0f, y, 0f);
    }
}