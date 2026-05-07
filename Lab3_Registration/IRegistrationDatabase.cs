namespace Lab3_Registration;

public interface IRegistrationDatabase
{
    void Add(RegistrationRecord record);
    RegistrationRecord? Get(string login, string password, string confirmation);
    bool Delete(string login, string password, string confirmation);
}
