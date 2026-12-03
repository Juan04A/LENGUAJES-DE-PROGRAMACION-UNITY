using UnityEngine;

public class Meta : MonoBehaviour
{
    public int multiplicadorMinimo = 1;
    public int multiplicadorMaximo = 5;

    private bool alcanzada = false;
    private BoxCollider2D caja;

    void Start()
    {
        caja = GetComponent<BoxCollider2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !alcanzada)
        {
            alcanzada = true;

            float altura = Mathf.InverseLerp(caja.bounds.min.y, caja.bounds.max.y, other.bounds.min.y);
            int multiplicador = Mathf.RoundToInt(Mathf.Lerp(multiplicadorMinimo, multiplicadorMaximo, altura));

            GameManager.Instance.MultiplicarPuntaje(multiplicador);
            GameManager.Instance.Victoria();
        }
    }

    void OnDrawGizmos()
    {
        BoxCollider2D cajaGizmo = GetComponent<BoxCollider2D>();
        if (cajaGizmo == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(cajaGizmo.bounds.center, cajaGizmo.bounds.size);
    }
}