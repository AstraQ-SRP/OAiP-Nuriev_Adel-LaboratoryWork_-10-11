using System.Windows;
using VoidAurora.Infrastructure;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var user = AuthService.Login(EmailTextBox.Text, PasswordBox.Password);
            AppSession.SignIn(user);

            var mainWindow = new MainWindow(showProfileOnLoad: true);
            mainWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        new RegisterWindow().ShowDialog();
    }

    private void ForgotPasswordButton_Click(object sender, RoutedEventArgs e)
    {
        new ForgotPasswordWindow().ShowDialog();
    }
}
