using UnityEngine;

public class Diamante : MonoBehaviour
{
    public int puntos = 2000;
    public AudioClip sonido;
    [Range(0f, 1f)] public float volumen = 0.7f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(puntos);
            GameManager.Instance.AddDiamante();

            if (sonido != null)
                AudioSource.PlayClipAtPoint(sonido, Camera.main.transform.position, volumen);

            Destroy(gameObject);
        }
    }
}