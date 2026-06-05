using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using VoidAurora.Infrastructure;
using VoidAurora.Models;
using VoidAurora.Services;
using VoidAurora.ViewModels;

namespace VoidAurora.Views;

public partial class MainWindow : Window
{
    private readonly bool _showProfileOnLoad;
    private bool _initialized;

    public MainWindow(bool showProfileOnLoad = false)
    {
        InitializeComponent();
        _showProfileOnLoad = showProfileOnLoad;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (!AppSession.IsAuthorized)
        {
            new LoginWindow().Show();
            Close();
            return;
        }

        if (_initialized)
        {
            return;
        }

        FillFilters();
        RefreshUserInfo();
        _initialized = true;
        LoadProducts();

        if (_showProfileOnLoad)
        {
            new ProfileWindow(AppSession.CurrentUser!).ShowDialog();
        }
    }

    private void Window_Activated(object? sender, EventArgs e)
    {
        if (AppSession.IsAuthorized)
        {
            RefreshHeaderCounts();
        }
    }

    private void FillFilters()
    {
        var types = ShopService.GetProductTypes();
        TypeComboBox.Items.Clear();
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Все типы", Tag = null });
        foreach (var type in types)
        {
            TypeComboBox.Items.Add(new ComboBoxItem { Content = type.Name, Tag = type.Id });
        }
        TypeComboBox.SelectedIndex = 0;

        var colors = ShopService.GetMaterialColors();
        ColorComboBox.Items.Clear();
        ColorComboBox.Items.Add(new ComboBoxItem { Content = "Все цвета", Tag = null });
        foreach (var color in colors)
        {
            ColorComboBox.Items.Add(new ComboBoxItem { Content = color.ColorName, Tag = color.Id });
        }
        ColorComboBox.SelectedIndex = 0;

        var brands = ShopService.GetBrands();
        BrandComboBox.Items.Clear();
        BrandComboBox.Items.Add(new ComboBoxItem { Content = "Все бренды", Tag = null });
        foreach (var brand in brands)
        {
            BrandComboBox.Items.Add(new ComboBoxItem { Content = brand.Name, Tag = brand.Id });
        }
        BrandComboBox.SelectedIndex = 0;
    }

    private void RefreshUserInfo()
    {
        AppSession.SignIn(AuthService.GetUserById(AppSession.CurrentUser!.Id));
        var user = AppSession.CurrentUser!;
        WelcomeTextBlock.Text = $"Добро пожаловать, {user.FullName}";
        AdminButton.Visibility = AppSession.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        RefreshHeaderCounts();
    }

    private void RefreshHeaderCounts()
    {
        var counts = ShopService.GetHeaderCounts(AppSession.CurrentUser!.Id);
        HeaderCountsTextBlock.Text = $"Избранное: {counts.favorites}   |   Товаров в корзине: {counts.cart}";
    }

    private ProductFilter BuildFilter()
    {
        decimal? min = null;
        if (decimal.TryParse(MinPriceTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var minValue))
        {
            min = minValue;
        }

        decimal? max = null;
        if (decimal.TryParse(MaxPriceTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var maxValue))
        {
            max = maxValue;
        }

        return new ProductFilter
        {
            ProductTypeId = GetSelectedTag(TypeComboBox),
            MaterialColorId = GetSelectedTag(ColorComboBox),
            BrandId = GetSelectedTag(BrandComboBox),
            MinPrice = min,
            MaxPrice = max,
            SortMode = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Без сортировки"
        };
    }

    private static int? GetSelectedTag(ComboBox comboBox)
    {
        return (comboBox.SelectedItem as ComboBoxItem)?.Tag is int value ? value : null;
    }

    private void LoadProducts()
    {
        try
        {
            var products = ShopService.GetProducts(BuildFilter());
            ProductsItemsControl.ItemsSource = products;
            ProductsCountTextBlock.Text = $"Найдено товаров: {products.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ApplyFiltersButton_Click(object sender, RoutedEventArgs e) => LoadProducts();

    private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
    {
        SortComboBox.SelectedIndex = 0;
        TypeComboBox.SelectedIndex = 0;
        ColorComboBox.SelectedIndex = 0;
        BrandComboBox.SelectedIndex = 0;
        MinPriceTextBox.Clear();
        MaxPriceTextBox.Clear();
        LoadProducts();
    }

    private void FiltersChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initialized)
        {
            LoadProducts();
        }
    }

    private void FiltersChangedText(object sender, TextChangedEventArgs e)
    {
        if (_initialized)
        {
            LoadProducts();
        }
    }

    private void DetailsButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is Product product)
        {
            var freshProduct = ShopService.GetProductById(product.Id);
            new ProductDetailsWindow(freshProduct).ShowDialog();
            RefreshHeaderCounts();
        }
    }

    private void AddToCartButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Product product)
        {
            return;
        }

        ShopService.AddToCart(AppSession.CurrentUser!.Id, product.Id);
        RefreshHeaderCounts();
        MessageBox.Show("Товар добавлен в корзину.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void AddToFavoritesButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Product product)
        {
            return;
        }

        ShopService.AddToFavorites(AppSession.CurrentUser!.Id, product.Id);
        RefreshHeaderCounts();
        MessageBox.Show("Товар добавлен в избранное.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ProfileButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshUserInfo();
        new ProfileWindow(AppSession.CurrentUser!).ShowDialog();
    }

    private void FavoritesButton_Click(object sender, RoutedEventArgs e)
    {
        new FavoritesWindow().ShowDialog();
        RefreshHeaderCounts();
    }

    private void CartButton_Click(object sender, RoutedEventArgs e)
    {
        new CartWindow().ShowDialog();
        RefreshHeaderCounts();
    }

    private void AdminButton_Click(object sender, RoutedEventArgs e)
    {
        new AdminWindow().ShowDialog();
        LoadProducts();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        AppSession.SignOut();
        new LoginWindow().Show();
        Close();
    }
}
