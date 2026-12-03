using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Fade : MonoBehaviour
{
    public static Fade Instance;
    public CanvasGroup grupo;
    public float duracion = 0.6f;
    public float esperaInicial = 0.2f;

    private bool cambiando = false;

    void Awake()
    {
        Instance = this;
        grupo.alpha = 1f;
        grupo.blocksRaycasts = true;
    }

    void Start()
    {
        StartCoroutine(Entrar());
    }

    IEnumerator Entrar()
    {
        yield return null;
        yield return new WaitForSecondsRealtime(esperaInicial);
        yield return StartCoroutine(Animar(1f, 0f));
    }

    public void CambiarEscena(string escena)
    {
        if (cambiando) return;
        cambiando = true;
        StartCoroutine(SalirA(escena));
    }

    IEnumerator SalirA(string escena)
    {
        yield return StartCoroutine(Animar(0f, 1f));
        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
    }

    IEnumerator Animar(float desde, float hasta)
    {
        grupo.blocksRaycasts = true;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
            grupo.alpha = Mathf.Lerp(desde, hasta, tiempo / duracion);
            yield return null;
        }

        grupo.alpha = hasta;
        grupo.blocksRaycasts = hasta > 0.5f;
    }
}