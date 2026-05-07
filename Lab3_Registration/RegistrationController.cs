namespace Lab3_Registration;

public sealed class RegistrationController
{
    private readonly IUserInputProvider _inputProvider;
    private readonly IRegistrationDatabase _database;
    private readonly IResultSender _sender;

    public RegistrationController(
        IUserInputProvider inputProvider,
        IRegistrationDatabase database,
        IResultSender sender)
    {
        _inputProvider = inputProvider;
        _database = database;
        _sender = sender;
    }

    public RegistrationResult Process()
    {
        var input = _inputProvider.GetInput();
        var cached = _database.Get(input.Login, input.Password, input.Confirmation);

        RegistrationResult result;
        if (cached is null)
        {
            result = RegistrationValidator.Validate(input.Login, input.Password, input.Confirmation);
            _database.Add(new RegistrationRecord(
                input.Login,
                input.Password,
                input.Confirmation,
                result.Success,
                result.Message));
        }
        else
        {
            result = cached.ToResult();
        }

        _sender.Send(result.ToResultLine());
        return result;
    }
}
