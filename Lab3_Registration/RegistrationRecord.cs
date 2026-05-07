namespace Lab3_Registration;

public sealed record RegistrationRecord(
    string Login,
    string Password,
    string Confirmation,
    bool AuthorizationResult,
    string ErrorMessage)
{
    public RegistrationResult ToResult() => new(AuthorizationResult, ErrorMessage);
}
