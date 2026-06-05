using System.Windows;
using VoidAurora.Data;
using VoidAurora.Views;

namespace VoidAurora;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        try
        {
            AppDbInitializer.Initialize();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить приложение.\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }
}
