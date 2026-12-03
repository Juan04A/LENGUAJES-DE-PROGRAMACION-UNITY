using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public string escenaJuego = "SampleScene";

    public void Jugar()
    {
        if (Fade.Instance != null)
        {
            Fade.Instance.CambiarEscena(escenaJuego);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(escenaJuego);
        }
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}