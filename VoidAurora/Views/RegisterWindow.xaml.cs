using System.Windows;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            AuthService.Register(
                FullNameTextBox.Text,
                EmailTextBox.Text,
                PhoneTextBox.Text,
                AddressTextBox.Text,
                PasswordBox.Password,
                ConfirmPasswordBox.Password,
                AdminCheckBox.IsChecked == true);

            MessageBox.Show("Аккаунт успешно создан.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
