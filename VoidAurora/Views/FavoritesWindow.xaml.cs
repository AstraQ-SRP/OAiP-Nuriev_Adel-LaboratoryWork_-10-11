using System.Windows;
using VoidAurora.Infrastructure;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class FavoritesWindow : Window
{
    public FavoritesWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => LoadData();

    private void LoadData()
    {
        var items = ShopService.GetFavoriteItems(AppSession.CurrentUser!.Id);
        FavoritesListBox.ItemsSource = items;
        CountTextBlock.Text = $"Товаров в избранном: {items.Count}";
    }

    private void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int productId)
        {
            new ProductDetailsWindow(ShopService.GetProductById(productId)).ShowDialog();
            LoadData();
        }
    }

    private void AddToCartButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int productId)
        {
            ShopService.AddToCart(AppSession.CurrentUser!.Id, productId);
            MessageBox.Show("Товар добавлен в корзину.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is int favoriteItemId)
        {
            ShopService.RemoveFromFavorites(favoriteItemId);
            LoadData();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
