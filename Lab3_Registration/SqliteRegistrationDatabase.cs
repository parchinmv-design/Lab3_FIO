using Microsoft.Data.Sqlite;

namespace Lab3_Registration;

public sealed class SqliteRegistrationDatabase : IRegistrationDatabase
{
    private readonly string _connectionString;

    public SqliteRegistrationDatabase(string databasePath)
    {
        var directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
        Initialize();
    }

    public void Add(RegistrationRecord record)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT OR REPLACE INTO registrations
            (login, password, confirmation, authorization_result, error_message)
            VALUES ($login, $password, $confirmation, $result, $message);
            """;
        command.Parameters.AddWithValue("$login", record.Login);
        command.Parameters.AddWithValue("$password", record.Password);
        command.Parameters.AddWithValue("$confirmation", record.Confirmation);
        command.Parameters.AddWithValue("$result", record.AuthorizationResult ? 1 : 0);
        command.Parameters.AddWithValue("$message", record.ErrorMessage);
        command.ExecuteNonQuery();
    }

    public RegistrationRecord? Get(string login, string password, string confirmation)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT login, password, confirmation, authorization_result, error_message
            FROM registrations
            WHERE login = $login AND password = $password AND confirmation = $confirmation;
            """;
        command.Parameters.AddWithValue("$login", login);
        command.Parameters.AddWithValue("$password", password);
        command.Parameters.AddWithValue("$confirmation", confirmation);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new RegistrationRecord(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetInt32(3) == 1,
            reader.GetString(4));
    }

    public bool Delete(string login, string password, string confirmation)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM registrations
            WHERE login = $login AND password = $password AND confirmation = $confirmation;
            """;
        command.Parameters.AddWithValue("$login", login);
        command.Parameters.AddWithValue("$password", password);
        command.Parameters.AddWithValue("$confirmation", confirmation);
        return command.ExecuteNonQuery() > 0;
    }

    private void Initialize()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS registrations (
                login TEXT NOT NULL,
                password TEXT NOT NULL,
                confirmation TEXT NOT NULL,
                authorization_result INTEGER NOT NULL,
                error_message TEXT NOT NULL,
                PRIMARY KEY (login, password, confirmation)
            );
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
