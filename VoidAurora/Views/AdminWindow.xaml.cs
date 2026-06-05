using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using VoidAurora.Models;
using VoidAurora.Services;

namespace VoidAurora.Views;

public partial class AdminWindow : Window
{
    private int _selectedProductId;
    private int _selectedUserId;

    public AdminWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ProductTypeComboBox.ItemsSource = ShopService.GetProductTypes();
        ColorEditorComboBox.ItemsSource = ShopService.GetMaterialColors();
        BrandEditorComboBox.ItemsSource = ShopService.GetBrands();
        UserRoleComboBox.ItemsSource = new[]
        {
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "User" }
        };

        LoadProducts();
        LoadUsers();
        PrepareNewProduct();
    }

    private void LoadProducts()
    {
        ProductsDataGrid.ItemsSource = ShopService.GetAllProductsForAdmin();
    }

    private void LoadUsers()
    {
        UsersDataGrid.ItemsSource = ShopService.GetUsersForAdmin();
    }

    private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsDataGrid.SelectedItem is not Product product)
        {
            return;
        }

        _selectedProductId = product.Id;
        NameTextBox.Text = product.Name;
        ShortDescriptionTextBox.Text = product.ShortDescription;
        LongDescriptionTextBox.Text = product.LongDescription;
        PriceTextBox.Text = product.Price.ToString(CultureInfo.InvariantCulture);
        ImageUrlTextBox.Text = product.ImageUrl;
        StockTextBox.Text = product.StockQuantity.ToString();
        ProductTypeComboBox.SelectedValue = product.ProductTypeId;
        ColorEditorComboBox.SelectedValue = product.MaterialColorId;
        BrandEditorComboBox.SelectedValue = product.BrandId;
        IsAvailableCheckBox.IsChecked = product.IsAvailable;
        UpdateEditorAvailability();
    }

    private void ProductTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateEditorAvailability();

    private void UpdateEditorAvailability()
    {
        var productTypeId = ProductTypeComboBox.SelectedValue is int value ? value : (int?)null;
        var isWatch = productTypeId == 5;
        ColorEditorComboBox.IsEnabled = !isWatch;
        BrandEditorComboBox.IsEnabled = isWatch;
    }

    private void NewProductButton_Click(object sender, RoutedEventArgs e) => PrepareNewProduct();

    private void PrepareNewProduct()
    {
        _selectedProductId = 0;
        NameTextBox.Clear();
        ShortDescriptionTextBox.Clear();
        LongDescriptionTextBox.Clear();
        PriceTextBox.Clear();
        ImageUrlTextBox.Clear();
        StockTextBox.Text = "10";
        ProductTypeComboBox.SelectedIndex = 0;
        ColorEditorComboBox.SelectedIndex = -1;
        BrandEditorComboBox.SelectedIndex = -1;
        IsAvailableCheckBox.IsChecked = true;
        ProductsDataGrid.SelectedItem = null;
        UpdateEditorAvailability();
    }

    private void SaveProductButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(PriceTextBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            {
                throw new InvalidOperationException("Укажите корректную цену.");
            }

            if (!int.TryParse(StockTextBox.Text, out var stock))
            {
                throw new InvalidOperationException("Укажите корректный остаток.");
            }

            if (ProductTypeComboBox.SelectedValue is not int productTypeId)
            {
                throw new InvalidOperationException("Выберите тип товара.");
            }

            var product = new Product
            {
                Id = _selectedProductId,
                Name = NameTextBox.Text.Trim(),
                ShortDescription = ShortDescriptionTextBox.Text.Trim(),
                LongDescription = LongDescriptionTextBox.Text.Trim(),
                Price = price,
                ImageUrl = ImageUrlTextBox.Text.Trim(),
                StockQuantity = stock,
                IsAvailable = IsAvailableCheckBox.IsChecked == true,
                ProductTypeId = productTypeId,
                MaterialColorId = ColorEditorComboBox.IsEnabled && ColorEditorComboBox.SelectedValue is int colorId ? colorId : null,
                BrandId = BrandEditorComboBox.IsEnabled && BrandEditorComboBox.SelectedValue is int brandId ? brandId : null
            };

            ShopService.SaveProduct(product);
            LoadProducts();
            PrepareNewProduct();
            MessageBox.Show("Товар сохранён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_selectedProductId == 0)
            {
                return;
            }

            ShopService.DeleteProduct(_selectedProductId);
            LoadProducts();
            PrepareNewProduct();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (UsersDataGrid.SelectedItem is not User user)
        {
            return;
        }

        _selectedUserId = user.Id;
        UserNameTextBlock.Text = user.FullName;
        UserEmailTextBlock.Text = user.Email;
        UserRoleComboBox.SelectedValue = user.RoleId;
    }

    private void SaveUserRoleButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_selectedUserId == 0 || UserRoleComboBox.SelectedValue is not int roleId)
            {
                return;
            }

            ShopService.UpdateUserRole(_selectedUserId, roleId);
            LoadUsers();
            MessageBox.Show("Роль обновлена.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_selectedUserId == 0)
            {
                return;
            }

            ShopService.DeleteUser(_selectedUserId);
            LoadUsers();
            _selectedUserId = 0;
            UserNameTextBlock.Text = string.Empty;
            UserEmailTextBlock.Text = string.Empty;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
