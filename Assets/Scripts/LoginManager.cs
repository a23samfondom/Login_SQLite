using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_InputField inputNickname; //Referencia del input field para el nickname
    [SerializeField] private TMP_InputField inputPassword; //Referencia del input field para el password
    [SerializeField] private TMP_Text errorText; //Referencia del mensaje para avisar de errores

    private DatabaseManager databaseManager; // Referencia para acceder al gestor de la base de datos

    private void Start()
    {
        // Obtiene el gestor de base de datos
        databaseManager = DatabaseManager.Instance;

        // Comprueba si el gestor no existe o la base de datos no está preparada
        if (databaseManager == null || !databaseManager.DatabaseReady)
        {
            errorText.text = "ERROR! Base de datos no disponible"; //Avisar por mensaje de error
        }
    }

    public void Registrar()
    {
        // Comprueba si el gestor no existe o la base de datos no está preparada
        if (databaseManager == null || !databaseManager.DatabaseReady)
        {
            errorText.text = "ERROR! Base de datos no disponible"; //Avisar por mensaje de error
            return;
        }

        // Obtiene el nombre introducido y elimina los espacios del principio y del final
        string username = inputNickname.text.Trim();

        // Obtiene la contraseña introducida
        string password = inputPassword.text;

        // Comprueba que los campos no estén vacíos
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            errorText.text = "ERROR! Rellena todos los campos"; //Avisar por mensaje de error
            return;
        }

        // Comprueba si el usuario ya existe
        if (databaseManager.UserExists(username))
        {
            errorText.text = "ERROR! Usuario ya existe"; //Avisar por mensaje de error
            return;
        }

        // Comprueba que la contraseña tenga al menos 8 caracteres
        if (password.Length < 8)
        {
            errorText.text = "ERROR! Contraseña tiene menos de 8 caracteres"; //Avisar por mensaje de error
            return;
        }

        // Registra el usuario
        databaseManager.RegisterUser(username, password);

        errorText.text = "Usuario registrado correctamente"; // Muestra un mensaje de confirmación

        // Limpia los campos
        inputNickname.text = "";
        inputPassword.text = "";
    }

    public void Login()
    {
        // Comprueba que la base de datos esté disponible
        if (databaseManager == null || !databaseManager.DatabaseReady)
        {
            errorText.text = "ERROR! Base de datos no disponible"; //Avisar por mensaje de error
            return;
        }

        // Obtiene los datos introducidos
        string username = inputNickname.text.Trim();
        string password = inputPassword.text;

        // Comprueba que los campos no estén vacíos
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            errorText.text = "ERROR! Rellena todos los campos"; //Avisar por mensaje de error
            return;
        }

        // Comprueba los datos de inicio de sesión
        if (databaseManager.LoginUser(username, password))
        {
            errorText.text = ""; //Limpiar mensaje de error

            // Cambia a la escena del juego
            SceneManager.LoadScene("WelcomeGame");
        }
        else { errorText.text = "ERROR! Datos inválidos, prueba de nuevo!"; } //Avisar por mensaje de error
    }
}