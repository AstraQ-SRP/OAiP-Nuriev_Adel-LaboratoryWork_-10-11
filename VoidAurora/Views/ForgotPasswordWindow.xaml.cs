using System.Windows;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class ForgotPasswordWindow : Window
{
    private string? _generatedCode;
    private bool _codeVerified;

    public ForgotPasswordWindow()
    {
        InitializeComponent();
    }

    private void SendCodeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _ = AuthService.GetUserByEmail(EmailTextBox.Text);
            _generatedCode = MailService.SendPasswordResetCode(EmailTextBox.Text.Trim());
            _codeVerified = false;
            MessageBox.Show("Код отправлен на почту.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void VerifyCodeButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_generatedCode))
        {
            MessageBox.Show("Сначала отправьте код.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _codeVerified = CodeTextBox.Text.Trim() == _generatedCode;
        MessageBox.Show(_codeVerified ? "Код подтверждён." : "Код неверный.",
            _codeVerified ? "Готово" : "Ошибка",
            MessageBoxButton.OK,
            _codeVerified ? MessageBoxImage.Information : MessageBoxImage.Error);
    }

    private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!_codeVerified)
            {
                throw new InvalidOperationException("Сначала подтвердите код из письма.");
            }

            AuthService.UpdatePasswordByEmail(EmailTextBox.Text, NewPasswordBox.Password);
            MessageBox.Show("Пароль успешно изменён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
