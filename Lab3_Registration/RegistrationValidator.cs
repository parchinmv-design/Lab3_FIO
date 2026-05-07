using System.Text.RegularExpressions;

namespace Lab3_Registration;

public static class RegistrationValidator
{
    private static readonly HashSet<string> ReservedLogins = new(StringComparer.OrdinalIgnoreCase)
    {
        "admin",
        "root",
        "user",
        "test_user",
        "support",
        "manager",
        "ivan_2024",
        "+7-999-111-2233",
        "demo@example.com"
    };

    private static readonly Regex PhoneRegex = new(@"^\+\d-\d{3}-\d{3}-\d{4}$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);
    private static readonly Regex PlainLoginRegex = new(@"^[A-Za-z0-9_]+$", RegexOptions.Compiled);
    private static readonly Regex CyrillicPasswordRegex = new(@"^[\p{IsCyrillic}\d\p{P}\p{S}]+$", RegexOptions.Compiled);

    public static RegistrationResult Validate(string login, string password, string confirmation)
    {
        try
        {
            ValidateLogin(login);
            ValidatePassword(password);
            ValidateConfirmation(password, confirmation);
            return new RegistrationResult(true, string.Empty);
        }
        catch (Exception exception)
        {
            return new RegistrationResult(false, exception.Message);
        }
    }

    private static void ValidateLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не должен быть пустым.");
        }

        if (login.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("Логин не должен содержать пробельные символы.");
        }

        if (ReservedLogins.Contains(login))
        {
            throw new ArgumentException("Логин уже занят.");
        }

        if (login.StartsWith('+'))
        {
            if (!PhoneRegex.IsMatch(login))
            {
                throw new ArgumentException("Телефон должен быть в формате +x-xxx-xxx-xxxx.");
            }

            return;
        }

        if (login.Contains('@'))
        {
            if (!EmailRegex.IsMatch(login))
            {
                throw new ArgumentException("Электронная почта должна быть в формате xxx@xxx.xxx.");
            }

            return;
        }

        if (login.Length < 5)
        {
            throw new ArgumentException("Строковый логин должен содержать минимум 5 символов.");
        }

        if (!PlainLoginRegex.IsMatch(login))
        {
            throw new ArgumentException("Строковый логин может содержать только латиницу, цифры и знак подчеркивания.");
        }
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Пароль не должен быть пустым.");
        }

        if (password.Length < 7)
        {
            throw new ArgumentException("Пароль должен содержать минимум 7 символов.");
        }

        if (password.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("Пароль не должен содержать пробельные символы.");
        }

        if (!CyrillicPasswordRegex.IsMatch(password))
        {
            throw new ArgumentException("Пароль может содержать только кириллицу, цифры и спецсимволы.");
        }

        if (!password.Any(ch => IsCyrillic(ch) && char.IsUpper(ch)))
        {
            throw new ArgumentException("Пароль должен содержать минимум одну заглавную кириллическую букву.");
        }

        if (!password.Any(ch => IsCyrillic(ch) && char.IsLower(ch)))
        {
            throw new ArgumentException("Пароль должен содержать минимум одну строчную кириллическую букву.");
        }

        if (!password.Any(char.IsDigit))
        {
            throw new ArgumentException("Пароль должен содержать минимум одну цифру.");
        }

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            throw new ArgumentException("Пароль должен содержать минимум один спецсимвол.");
        }
    }

    private static void ValidateConfirmation(string password, string confirmation)
    {
        if (string.IsNullOrEmpty(confirmation))
        {
            throw new ArgumentException("Подтверждение пароля не должно быть пустым.");
        }

        if (password != confirmation)
        {
            throw new ArgumentException("Пароль и подтверждение пароля должны совпадать.");
        }
    }

    private static bool IsCyrillic(char ch) => ch >= '\u0400' && ch <= '\u04FF';
}
