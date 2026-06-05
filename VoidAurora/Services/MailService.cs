using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace VoidAurora.Services;

public static class MailService
{
    public static string SendPasswordResetCode(string toEmail)
    {
        var host = ConfigurationManager.AppSettings["SmtpHost"];
        var email = ConfigurationManager.AppSettings["SmtpEmail"];
        var password = ConfigurationManager.AppSettings["SmtpPassword"];
        var displayName = ConfigurationManager.AppSettings["SmtpDisplayName"] ?? "VoidAurora";
        var portText = ConfigurationManager.AppSettings["SmtpPort"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("SMTP не настроен. Заполните SmtpEmail и SmtpPassword в App.config.");
        }

        _ = int.TryParse(portText, out var port);
        if (port == 0)
        {
            port = 587;
        }

        var code = Random.Shared.Next(100000, 999999).ToString();

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(email, password)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(email, displayName),
            Subject = "Код подтверждения VoidAurora",
            Body = $"<h2>Код восстановления пароля</h2><p>Ваш код: <b>{code}</b></p><p>Если это были не вы, просто проигнорируйте письмо.</p>",
            IsBodyHtml = true,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        message.To.Add(toEmail);
        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
        client.Send(message);
        return code;
    }
}
