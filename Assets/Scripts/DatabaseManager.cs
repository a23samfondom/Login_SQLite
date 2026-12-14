using UnityEngine;
using System.Data;
using Mono.Data.Sqlite;

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance; // Guarda la instancia del gestor de base de datos
    private string dbPath; // Guarda la ruta donde se encuentra la base de datos
    private IDbConnection connection; // Guarda la conexión con SQLite
    public int CurrentUserID { get; private set; } // Guarda el ID del usuario que ha iniciado sesión
    public bool DatabaseReady { get; private set; } = false; // Indica si la base de datos está preparada

    private void Awake()
    {
        // Evita tener dos gestores de base de datos
        if (Instance != null && Instance != this) { Destroy(gameObject); return;}

        
        Instance = this; // Guarda este objeto para utilizarlo entre escenas
        DontDestroyOnLoad(gameObject); // Mantiene el objeto al cambiar de escena

        // Ruta de la base de datos
        dbPath = "URI=file:" + Application.dataPath + "/Users.sqlite";

        // Abre la conexión y crea las tablas
        OpenConnection();
        CreateTable();

        DatabaseReady = true; // Avisar de que la base de datos está lista
    }

    public void OpenConnection()
    {
        // Comprueba si la conexión ya está abierta
        if (connection != null && connection.State == ConnectionState.Open) { return; }

        // Crea la conexión con SQLite
        connection = new SqliteConnection(dbPath);
        connection.Open();

        Debug.Log("Conexión SQLite establecida correctamente");
    }

    private void CreateTable()
    {
        IDbCommand command = connection.CreateCommand();

        // Crea la tabla de usuarios (UserID -> ID que se autoincrementa por cada registro | Username -> Nombre unico | Password -> Contraseña minimo 8 caracteres)
        command.CommandText = @"CREATE TABLE IF NOT EXISTS Users
                                (
                                    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Username TEXT UNIQUE NOT NULL,
                                    Password TEXT NOT NULL CHECK(length(Password) >= 8)
                                );";
        
        command.ExecuteNonQuery(); // Ejecuta la consulta para crear la tabla

        // Crea la tabla de usuarios (UserID -> ID de la tabla de Users | BestScore -> Valor de clicks, 0 por defecto)
        command.CommandText = @"CREATE TABLE IF NOT EXISTS GameStats
                                (
                                    UserID INTEGER PRIMARY KEY,
                                    BestScore INTEGER DEFAULT 0,
                                    FOREIGN KEY (UserID) REFERENCES Users(UserID)
                                );";

        command.ExecuteNonQuery(); // Ejecuta la consulta para crear la tabla

        command.Dispose(); // Libera los recursos utilizados por el comando

        Debug.Log("Tablas creadas correctamente");
    }

    private void OnDestroy() // Se ejecuta cuando se destruye el objeto
    {
        
        if (Instance == this) // Comprueba si este objeto es el gestor principal
        {
            if (connection != null) // Comprueba si existe una conexión
            {
                connection.Close(); // Cierra la conexión con SQLite
                connection.Dispose(); // Libera los recursos de la conexión
            }
            Instance = null; // Elimina la referencia a la instancia
        }
    }

    public void RegisterUser(string username, string password) // Método para registrar un usuario nuevo
    {
        // Inserta el nuevo usuario
        IDbCommand command = connection.CreateCommand(); // Crea un comando SQL
        command.CommandText = "INSERT INTO Users (Username, Password) VALUES (@username, @password)"; // Inserta el nombre y la contraseña
        command.Parameters.Add(new SqliteParameter("@username", username)); // Añade el nombre como parámetro
        command.Parameters.Add(new SqliteParameter("@password", password)); // Añade la contraseña como parámetro
        command.ExecuteNonQuery(); // Ejecuta la consulta de registro
        command.Dispose(); // Libera los recursos del comando

        // Busca el ID del usuario registrado
        command = connection.CreateCommand(); // Crea otro comando SQL
        command.CommandText = "SELECT UserID FROM Users WHERE Username = @username"; // Busca el ID del usuario registrado
        command.Parameters.Add(new SqliteParameter("@username", username)); // Añade el nombre como parámetro
        int userID = System.Convert.ToInt32(command.ExecuteScalar()); // Obtiene el ID del usuario
        command.Dispose(); // Libera los recursos del comando

        // Crea su registro inicial de récord
        command = connection.CreateCommand(); // Crea otro comando SQL
        command.CommandText = "INSERT INTO GameStats (UserID, BestScore) VALUES (@id, 0)"; // Crea su registro inicial de récord
        command.Parameters.Add(new SqliteParameter("@id", userID)); // Añade el ID del usuario como parámetro
        command.ExecuteNonQuery(); // Ejecuta la consulta de registro
        command.Dispose(); // Libera los recursos del comando

        Debug.Log("Usuario registrado correctamente");
    }

    public bool UserExists(string username) // Método para comprobar si un usuario ya existe
    {
        
        IDbCommand command = connection.CreateCommand(); // Crea un comando SQL
        command.CommandText = "SELECT Username FROM Users WHERE Username = @username"; // Busca el nombre en la tabla Users
        command.Parameters.Add(new SqliteParameter("@username", username)); // Añade el nombre como parámetro

        IDataReader reader = command.ExecuteReader(); // Ejecuta la consulta y obtiene los resultados
        bool exists = reader.Read(); // Comprueba si se ha encontrado algún resultado

        reader.Close(); // Cierra el lector de datos
        command.Dispose(); // Libera los recursos del comando

        return exists; // Devuelve si el usuario existe o no
    }

    public bool LoginUser(string username, string password) // Método para iniciar sesión
    {
        
        IDbCommand command = connection.CreateCommand(); // Crea un comando SQL
        command.CommandText = "SELECT UserID FROM Users WHERE Username = @username AND Password = @password"; // Busca un usuario con ese nombre y contraseña
        command.Parameters.Add(new SqliteParameter("@username", username)); // Añade el nombre como parámetro
        command.Parameters.Add(new SqliteParameter("@password", password)); // Añade la contraseña como parámetro

        object result = command.ExecuteScalar(); // Ejecuta la consulta y obtiene el ID del usuario
        command.Dispose(); // Libera los recursos del comando

        
        if (result == null || result == System.DBNull.Value) // Comprueba si no se ha encontrado ningún usuario
        {
            CurrentUserID = 0; // Deja la sesión sin ningún usuario conectado
            return false; // Indica que el inicio de sesión ha fallad
        }

        // Guarda el ID del usuario conectado
        CurrentUserID = System.Convert.ToInt32(result);

        Debug.Log("Usuario conectado: " + username + " | ID: " + CurrentUserID);

        return true; // Indica que el inicio de sesión ha sido correcto
    }

    public int GetBestScore()
    {
        // Comprueba que haya un usuario conectado
        if (CurrentUserID <= 0) { return 0; } // Devuelve cero si no hay ningún usuario conectado

        // Busca el récord del usuario actual
        IDbCommand command = connection.CreateCommand(); // Crea un comando SQL
        command.CommandText = "SELECT BestScore FROM GameStats WHERE UserID = @id"; // Busca el récord del usuario actual
        command.Parameters.Add(new SqliteParameter("@id", CurrentUserID)); // Añade el ID como parámetro

        object result = command.ExecuteScalar(); // Ejecuta la consulta y obtiene el récord
        command.Dispose(); // Libera los recursos del comando

        // Comprueba si no existe ningún récord guardado
        if (result == null || result == System.DBNull.Value) { return 0; } // Devuelve cero si no hay récord

        return System.Convert.ToInt32(result); // Devuelve el récord convertido a número entero
    }

    public void SaveBestScore(int score) // Método para guardar un nuevo récord
    {
        // Comprueba que haya un usuario conectado
        if (CurrentUserID <= 0) { return; } // Detiene el método si no hay ningún usuario

        // Guarda el resultado solo si supera el récord anterior
        if (score > GetBestScore())
        {
            IDbCommand command = connection.CreateCommand(); // Crea un comando SQL
            command.CommandText = "INSERT OR REPLACE INTO GameStats (UserID, BestScore) VALUES (@id, @score)"; // Guarda o actualiza el récord
            command.Parameters.Add(new SqliteParameter("@id", CurrentUserID)); // Añade el ID del usuario como parámetro
            command.Parameters.Add(new SqliteParameter("@score", score)); // Añade la nueva puntuación como parámetro
            command.ExecuteNonQuery(); // Ejecuta la consulta para guardar el récord
            command.Dispose(); // Libera los recursos del comando

            Debug.Log("Nuevo récord guardado: " + score);
        }
    }

    public void LogOut() // Método para cerrar la sesión
    {
        CurrentUserID = 0; // Elimina el usuario conectado de la sesión

        Debug.Log("Sesión cerrada correctamente");
    }
}
