using System.Windows;
using VoidAurora.Models;

namespace VoidAurora.Views;

public partial class ProfileWindow : Window
{
    public ProfileWindow(User user)
    {
        InitializeComponent();
        IdTextBlock.Text = user.Id.ToString();
        FullNameTextBlock.Text = user.FullName;
        EmailTextBlock.Text = user.Email;
        PhoneTextBlock.Text = user.Phone;
        AddressTextBlock.Text = user.Address;
        RoleTextBlock.Text = user.Role?.Name ?? "Не указана";
        CreatedAtTextBlock.Text = user.CreatedAt.ToString("dd.MM.yyyy HH:mm");
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
