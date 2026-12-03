using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    private const string MONO_INICIO = "<mspace=0.6em>";
    private const string MONO_FIN = "</mspace>";

    public static GameManager Instance;
    public GameObject hud;
    public GameObject gameOverPanel;
    public GameObject victoriaPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI monedasText;
    public TextMeshProUGUI puntajeFinalText;
    public Image[] iconosDiamantes;
    public Color colorDiamanteLleno = Color.white;
    public Color colorDiamanteVacio = new Color(0f, 0f, 0f, 0.35f);
    public AudioSource musica;
    public AudioSource efectos;
    public AudioClip sonidoGameOver;
    public AudioClip sonidoVictoria;
    public AudioClip sonidoVidaExtra;
    [Range(0f, 1f)] public float volumenGameOver = 0.5f;
    [Range(0f, 1f)] public float volumenVictoria = 0.5f;
    [Range(0f, 1f)] public float volumenVidaExtra = 0.6f;
    public int monedasParaVida = 100;
    public int diamantesParaVida = 3;
    public int digitosMonedas = 3;
    public PlayerMovement jugador;
    public ObjetivoCamara objetivoCamara;
    public float caminarAntesDeCelebrar = 1f;
    public float tiempoCelebrando = 1.5f;
    public float salidaMinima = 1.5f;
    public float pausaFinal = 0.3f;
    public string escenaMenu = "MenuPrincipal";

    private int score = 0;
    private int monedas = 0;
    private int monedasTotales = 0;
    private int diamantes = 0;
    private int multiplicadorMeta = 1;
    private bool juegoTerminado = false;
    private VidaJugador vidaJugador;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (jugador != null)
            vidaJugador = jugador.GetComponent<VidaJugador>();

        ActualizarHUD();
    }

    public void AddScore(int amount)
    {
        score += amount;
        ActualizarHUD();
    }

    public void MultiplicarPuntaje(int factor)
    {
        multiplicadorMeta = factor;
        score *= factor;
        ActualizarHUD();
    }

    public void AddMoneda(int cantidad)
    {
        monedas += cantidad;
        monedasTotales += cantidad;

        while (monedas >= monedasParaVida)
        {
            monedas -= monedasParaVida;
            DarVidaExtra();
        }

        ActualizarHUD();
    }

    public void AddDiamante()
    {
        diamantes++;

        if (diamantes % diamantesParaVida == 0)
            DarVidaExtra();

        ActualizarHUD();
    }

    void DarVidaExtra()
    {
        if (vidaJugador != null)
            vidaJugador.Curar(1);

        if (sonidoVidaExtra != null && efectos != null)
            efectos.PlayOneShot(sonidoVidaExtra, volumenVidaExtra);
    }

    void ActualizarHUD()
    {
        if (scoreText != null)
            scoreText.text = MONO_INICIO + score + MONO_FIN;

        if (monedasText != null)
            monedasText.text = MONO_INICIO + "x" + monedas.ToString().PadLeft(digitosMonedas) + MONO_FIN;

        if (iconosDiamantes != null)
        {
            int encendidos = diamantes % diamantesParaVida;
            if (encendidos == 0 && diamantes > 0)
                encendidos = diamantesParaVida;

            for (int i = 0; i < iconosDiamantes.Length; i++)
                iconosDiamantes[i].color = i < encendidos ? colorDiamanteLleno : colorDiamanteVacio;
        }
    }

    public void GameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        Time.timeScale = 0f;

        if (hud != null)
            hud.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (musica != null)
            musica.Stop();

        if (sonidoGameOver != null && efectos != null)
            efectos.PlayOneShot(sonidoGameOver, volumenGameOver);
    }

    public void Victoria()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        StartCoroutine(SecuenciaVictoria());
    }

    IEnumerator SecuenciaVictoria()
    {
        if (musica != null)
            musica.Stop();

        float duracionMusica = 0f;
        if (sonidoVictoria != null && efectos != null)
        {
            efectos.PlayOneShot(sonidoVictoria, volumenVictoria);
            duracionMusica = sonidoVictoria.length;
        }

        jugador.CaminarAutomatico();
        yield return new WaitForSeconds(caminarAntesDeCelebrar);

        jugador.Detenerse();
        jugador.Celebrar(true);
        yield return new WaitForSeconds(tiempoCelebrando);

        jugador.Celebrar(false);
        jugador.CaminarAutomatico();

        if (objetivoCamara != null)
            objetivoCamara.enabled = false;

        float restante = duracionMusica - caminarAntesDeCelebrar - tiempoCelebrando;
        yield return new WaitForSeconds(Mathf.Max(restante, salidaMinima) + pausaFinal);

        Time.timeScale = 0f;

        if (victoriaPanel != null)
            victoriaPanel.SetActive(true);

        if (puntajeFinalText != null)
            puntajeFinalText.text = "Monedas x " + monedasTotales
                + "\nDiamantes x " + diamantes
                + "\nBonus meta x" + multiplicadorMeta
                + "\n\nPuntaje " + score;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}