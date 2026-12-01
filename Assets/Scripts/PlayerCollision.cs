using UnityEngine;

public class PlayerCollision : MonoBehaviour
{

    public AudioClip crashSound;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
            {
                AudioSource.PlayClipAtPoint(crashSound, transform.position);
                GameManager.Instance.GameOver();
            }
    }

}