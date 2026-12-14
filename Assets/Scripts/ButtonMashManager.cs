using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ButtonMashManager : MonoBehaviour
{
    [SerializeField] private TMP_Text clicksText; //Referencia para mostrar valor clicks durante la partida
    [SerializeField] private TMP_Text timerText; //Referencia para mostrar segundos durante la partida
    [SerializeField] private TMP_Text bestScoreText; //Referencia para mayor valor clicks

    private DatabaseManager databaseManager; // Referencia al gestor de la base de datos

    private int clicks = 0; // Número de clics realizados
    private float time = 5f; // Tiempo inicial de la partida
    private bool gameActive = false; // Indica si la partida está en marcha
    private bool gameFinished = false; // Indica si la partida ha terminado

    private void Start()
    {
        databaseManager = DatabaseManager.Instance; // Obtiene la instancia del gestor de base de datos

        // Inicializa los textos
        clicksText.text = "0";
        timerText.text = "5";

        // Muestra el récord del usuario conectado
        bestScoreText.text = "MEJOR RÉCORD: " + databaseManager.GetBestScore();
    }

    private void Update()
    {
        // Comprueba si la partida está activa
        if (gameActive)
        {
            // Reduce el tiempo restante
            time -= Time.deltaTime;

            timerText.text = Mathf.Ceil(time).ToString(); // Actualiza el texto del temporizador redondeando los segundos hacia arriba

            // Comprueba si se ha terminado el tiempo
            if (time <= 0)
            {
                time = 0; // Establece el tiempo restante en cero
                gameActive = false; // Desactiva la partida
                gameFinished = true; // Indica que la partida ha terminado

                timerText.text = "0"; // Muestra el temporizador a cero

                // Guarda el récord si se ha superado
                databaseManager.SaveBestScore(clicks);

                // Actualiza el texto del récord
                bestScoreText.text = "MEJOR RÉCORD: " + databaseManager.GetBestScore();

                // Reinicia los valores de la partida
                RestartGame();
            }
        }
    }

    public void AddClick()
    {
        // Evita contar clics si la partida ha terminado
        if (gameFinished) { return; } // Evita que se sigan contando clics

        // Inicia el temporizador con el primer clic
        if (!gameActive)
        {
            gameActive = true; // Activa la partida con el primer clic
            clicksText.color = Color.green; // Cambia el color del contador a verde
            timerText.color = Color.green; // Cambia el color del temporizador a verde
        }
        clicks++; // Aumenta en uno el número de clics
        clicksText.text = clicks.ToString(); // Actualiza el texto con el número de clics
    }

    public void RestartGame()
    {
        // Reinicia los valores de la partida
        clicks = 0;
        time = 5f;
        gameActive = false;
        gameFinished = false;

        // Actualiza los textos
        clicksText.text = "0";
        timerText.text = "5";

        // Recupera los colores originales
        clicksText.color = Color.white;
        timerText.color = Color.white;
    }

    public void Logout()
    {
        // Cierra la sesión del usuario
        databaseManager.LogOut();

        // Vuelve a la escena de login
        SceneManager.LoadScene("Formulario");
    }
}