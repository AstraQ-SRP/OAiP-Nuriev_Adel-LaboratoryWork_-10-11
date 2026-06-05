using System.Windows;
using System.Windows.Media.Imaging;
using VoidAurora.Infrastructure;
using VoidAurora.Models;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class ProductDetailsWindow : Window
{
    private readonly Product _product;

    public ProductDetailsWindow(Product product)
    {
        InitializeComponent();
        _product = product;
        FillData();
    }

    private void FillData()
    {
        TypeTextBlock.Text = _product.ProductType?.Name ?? "Товар";
        NameTextBlock.Text = _product.Name;
        MetaTextBlock.Text = _product.ProductTypeId == 5
            ? $"Бренд: {_product.Brand?.Name ?? "-"}"
            : $"Цвет материала: {_product.MaterialColor?.ColorName ?? "-"}";
        PriceTextBlock.Text = $"{_product.Price:N0} ₽";
        ShortDescriptionTextBlock.Text = _product.ShortDescription;
        LongDescriptionTextBlock.Text = _product.LongDescription;

        var converter = (Converters.ImagePathConverter)FindResource("ImagePathConverter");
        ProductImage.Source = converter.Convert(_product.ImageUrl, typeof(BitmapImage), null!, System.Globalization.CultureInfo.CurrentCulture) as BitmapImage;
    }

    private void AddToCartButton_Click(object sender, RoutedEventArgs e)
    {
        if (!AppSession.IsAuthorized)
        {
            MessageBox.Show("Сначала войдите в аккаунт.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ShopService.AddToCart(AppSession.CurrentUser!.Id, _product.Id);
        MessageBox.Show("Товар добавлен в корзину.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void AddToFavoritesButton_Click(object sender, RoutedEventArgs e)
    {
        if (!AppSession.IsAuthorized)
        {
            MessageBox.Show("Сначала войдите в аккаунт.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ShopService.AddToFavorites(AppSession.CurrentUser!.Id, _product.Id);
        MessageBox.Show("Товар добавлен в избранное.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
