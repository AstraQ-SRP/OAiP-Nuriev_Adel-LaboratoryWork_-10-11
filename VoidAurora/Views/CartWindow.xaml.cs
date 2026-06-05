using System.Windows;
using VoidAurora.Infrastructure;
using VoidAurora.Services;
using VoidAurora.ViewModels;

namespace VoidAurora.Views;

public partial class CartWindow : Window
{
    private List<CartDisplayItem> _items = new();

    public CartWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => LoadData();

    private void LoadData()
    {
        _items = ShopService.GetCartItems(AppSession.CurrentUser!.Id);
        CartListBox.ItemsSource = _items;
        CartInfoTextBlock.Text = $"Позиций в корзине: {_items.Count}";
        TotalTextBlock.Text = $"Сумма: {_items.Sum(i => i.TotalPrice):N0} ₽";
    }

    private void IncreaseButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int cartItemId)
        {
            ShopService.IncreaseCartQuantity(cartItemId);
            LoadData();
        }
    }

    private void DecreaseButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int cartItemId)
        {
            ShopService.DecreaseCartQuantity(cartItemId);
            LoadData();
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int cartItemId)
        {
            ShopService.RemoveCartItem(cartItemId);
            LoadData();
        }
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int productId)
        {
            new ProductDetailsWindow(ShopService.GetProductById(productId)).ShowDialog();
            LoadData();
        }
    }

    private void CheckoutButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_items.Any())
        {
            MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        new CheckoutWindow().ShowDialog();
        LoadData();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
