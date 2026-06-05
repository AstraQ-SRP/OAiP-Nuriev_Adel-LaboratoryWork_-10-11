using System.Windows;
using System.Windows.Controls;
using VoidAurora.Infrastructure;
using VoidAurora.Services;
using VoidAurora.ViewModels;

namespace VoidAurora.Views;

public partial class CheckoutWindow : Window
{
    private List<CartDisplayItem> _items = new();

    public CheckoutWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _items = ShopService.GetCartItems(AppSession.CurrentUser!.Id);
        OrderItemsListBox.ItemsSource = _items;
        OrderTotalTextBlock.Text = $"{_items.Sum(i => i.TotalPrice):N0} ₽";
        AddressTextBox.Text = AppSession.CurrentUser?.Address ?? string.Empty;
    }

    private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var paymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Карта";
            var order = ShopService.CreateOrderFromCart(AppSession.CurrentUser!.Id, AddressTextBox.Text, paymentMethod);
            MessageBox.Show($"Заказ №{order.Id} создан. Статус: {order.Status}. Кнопка оплаты специально недоступна, потому что я так решил.",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
