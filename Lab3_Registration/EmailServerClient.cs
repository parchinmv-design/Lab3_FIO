namespace Lab3_Registration;

public sealed class EmailServerClient : IResultSender
{
    private readonly List<string> _sentMessages = [];

    public IReadOnlyList<string> SentMessages => _sentMessages;

    public void Send(string resultLine)
    {
        if (string.IsNullOrWhiteSpace(resultLine))
        {
            throw new ArgumentException("Строка результата не должна быть пустой.");
        }

        _sentMessages.Add($"EMAIL_SENT: {resultLine}");
    }
}
