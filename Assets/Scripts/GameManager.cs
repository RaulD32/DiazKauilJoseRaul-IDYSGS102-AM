using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton simple para acceder desde otros scripts
    public static GameManager Instancia;

    [Header("UI")]
    public GameObject panelVictoria;
    public GameObject panelDerrota;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MostrarVictoria()
    {
        Debug.Log("¡Nivel Completado!");
        panelVictoria.SetActive(true);
        Time.timeScale = 0; // Pausar el juego
    }

    public void MostrarDerrota()
    {
        Debug.Log("Has perdido");
        panelDerrota.SetActive(true);
        Time.timeScale = 0;
    }

    // RT-02: Uso de Async/Await
    public async void ReiniciarNivel()
    {
        Debug.Log("Reiniciando nivel");
        
        Time.timeScale = 1;

        await Awaitable.WaitForSecondsAsync(0.1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}