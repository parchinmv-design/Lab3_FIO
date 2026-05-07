namespace Lab3_Registration;

public sealed record RegistrationInput(string Login, string Password, string Confirmation);

public sealed record RegistrationResult(bool Success, string Message)
{
    public string ToResultLine() => Success ? "True" : $"False: {Message}";
}
