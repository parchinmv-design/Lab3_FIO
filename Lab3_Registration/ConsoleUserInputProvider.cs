namespace Lab3_Registration;

public sealed class ConsoleUserInputProvider : IUserInputProvider
{
    public RegistrationInput GetInput()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine() ?? string.Empty;
        Console.Write("Пароль: ");
        var password = Console.ReadLine() ?? string.Empty;
        Console.Write("Подтверждение пароля: ");
        var confirmation = Console.ReadLine() ?? string.Empty;

        return new RegistrationInput(login, password, confirmation);
    }
}
