using Lab3_Registration;

namespace Lab3_Registration.Tests;

public sealed class RegistrationIntegrationTests
{
    [Fact]
    public void Controller_WhenRecordIsAbsent_ValidatesAddsToDatabaseSendsAndReturnsResult()
    {
        var databasePath = NewDatabasePath();
        var database = new SqliteRegistrationDatabase(databasePath);
        var input = new StubInputProvider(new RegistrationInput("student_01", "Пароль1!", "Пароль1!"));
        var sender = new StubResultSender();
        var controller = new RegistrationController(input, database, sender);

        var result = controller.Process();
        var stored = database.Get("student_01", "Пароль1!", "Пароль1!");

        Assert.True(result.Success);
        Assert.NotNull(stored);
        Assert.True(stored.AuthorizationResult);
        Assert.Equal(["True"], sender.Messages);
    }

    [Fact]
    public void Controller_WhenRecordExists_UsesDatabaseValueAndDoesNotAddDuplicate()
    {
        var databasePath = NewDatabasePath();
        var database = new SqliteRegistrationDatabase(databasePath);
        database.Add(new RegistrationRecord("cached_user", "Пароль1!", "Пароль1!", false, "Результат взят из БД."));
        var input = new StubInputProvider(new RegistrationInput("cached_user", "Пароль1!", "Пароль1!"));
        var sender = new StubResultSender();
        var controller = new RegistrationController(input, database, sender);

        var result = controller.Process();
        var stored = database.Get("cached_user", "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Equal("Результат взят из БД.", result.Message);
        Assert.Equal("Результат взят из БД.", stored?.ErrorMessage);
        Assert.Equal(["False: Результат взят из БД."], sender.Messages);
    }

    [Fact]
    public void Controller_WithInvalidInput_StoresFailedResultAndSendsError()
    {
        var databasePath = NewDatabasePath();
        var database = new SqliteRegistrationDatabase(databasePath);
        var input = new StubInputProvider(new RegistrationInput("usr", "Пароль1!", "Пароль1!"));
        var sender = new StubResultSender();
        var controller = new RegistrationController(input, database, sender);

        var result = controller.Process();
        var stored = database.Get("usr", "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("минимум 5", result.Message);
        Assert.NotNull(stored);
        Assert.False(stored.AuthorizationResult);
        Assert.Contains("False: Строковый логин", sender.Messages.Single());
    }

    [Fact]
    public void SqliteDatabase_AddGetDelete_PerformsCrudOperations()
    {
        var database = new SqliteRegistrationDatabase(NewDatabasePath());
        var record = new RegistrationRecord("crud_user", "Пароль1!", "Пароль1!", true, string.Empty);

        database.Add(record);
        var loaded = database.Get("crud_user", "Пароль1!", "Пароль1!");
        var deleted = database.Delete("crud_user", "Пароль1!", "Пароль1!");
        var afterDelete = database.Get("crud_user", "Пароль1!", "Пароль1!");

        Assert.Equal(record, loaded);
        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public void ConsoleInputProvider_ReadsThreeInputLines()
    {
        var originalIn = Console.In;
        try
        {
            Console.SetIn(new StringReader("console_user\nПароль1!\nПароль1!\n"));
            var provider = new ConsoleUserInputProvider();

            var input = provider.GetInput();

            Assert.Equal(new RegistrationInput("console_user", "Пароль1!", "Пароль1!"), input);
        }
        finally
        {
            Console.SetIn(originalIn);
        }
    }

    [Fact]
    public void EmailServerClient_StoresSentMessage()
    {
        var client = new EmailServerClient();

        client.Send("True");

        Assert.Equal(["EMAIL_SENT: True"], client.SentMessages);
    }

    [Fact]
    public void EmailServerClient_RejectsEmptyMessage()
    {
        var client = new EmailServerClient();

        Assert.Throws<ArgumentException>(() => client.Send(""));
    }

    private static string NewDatabasePath()
    {
        return Path.Combine(Path.GetTempPath(), $"lab3-registration-{Guid.NewGuid():N}.db");
    }

    private sealed class StubInputProvider(RegistrationInput input) : IUserInputProvider
    {
        public RegistrationInput GetInput() => input;
    }

    private sealed class StubResultSender : IResultSender
    {
        public List<string> Messages { get; } = [];

        public void Send(string resultLine)
        {
            Messages.Add(resultLine);
        }
    }
}
