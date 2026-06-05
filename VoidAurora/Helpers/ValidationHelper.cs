using System.Net.Mail;

namespace VoidAurora.Helpers;

public static class ValidationHelper
{
    public static void EnsureRegistrationData(string fullName, string email, string phone, string address, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Заполните обязательные поля: ФИО, email и пароль.");
        }

        if (!IsFullNameValid(fullName))
        {
            throw new InvalidOperationException("ФИО должно содержать только русские буквы, пробелы и дефис.");
        }

        if (!IsEmailValid(email))
        {
            throw new InvalidOperationException("Укажите корректный email.");
        }

        if (password.Length < 6)
        {
            throw new InvalidOperationException("Пароль должен содержать минимум 6 символов.");
        }

        if (password != confirmPassword)
        {
            throw new InvalidOperationException("Пароли не совпадают.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new InvalidOperationException("Укажите номер телефона.");
        }

        if (!IsRussianPhoneNumberValid(phone))
        {
            throw new InvalidOperationException("Укажите корректный российский номер телефона.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new InvalidOperationException("Укажите адрес доставки.");
        }
    }

    private static bool IsFullNameValid(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return false;

        var regex = new System.Text.RegularExpressions.Regex(@"^[А-Яа-яЁё\s\-]+$");
        return regex.IsMatch(fullName) && !fullName.StartsWith(" ") && !fullName.EndsWith(" ");
    }

    private static bool IsRussianPhoneNumberValid(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        var digitsOnly = System.Text.RegularExpressions.Regex.Replace(phone, @"\D", "");

        if (digitsOnly.Length != 11)
            return false;

        if (digitsOnly[0] != '7' && digitsOnly[0] != '8')
            return false;

        return true;
    }

    public static void EnsureLoginData(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Введите email и пароль.");
        }

        if (!IsEmailValid(email))
        {
            throw new InvalidOperationException("Email введён некорректно.");
        }
    }

    private static bool IsEmailValid(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
