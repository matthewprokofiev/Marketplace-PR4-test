using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class CatalogPage : Page
{
    public CatalogPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (cbCategory.ItemsSource == null)
            {
                List<CategoryDto> categories = await ApiService.Get<List<CategoryDto>>("Category");
                categories.Insert(0, new CategoryDto { ID = 0, Name = "Все категории" });
                cbCategory.ItemsSource = categories;
                cbCategory.SelectedIndex = 0;
            }
            await LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async Task LoadProducts()
    {
        string url = "Product?name=" + Uri.EscapeDataString(txtSearch.Text.Trim());

        if (cbCategory.SelectedItem is CategoryDto category && category.ID > 0)
            url += "&categoryId=" + category.ID;

        if (txtMinPrice.Text.Trim() != "")
        {
            if (!decimal.TryParse(txtMinPrice.Text, out decimal minPrice))
            {
                MessageBox.Show("Цена «от» должна быть числом");
                return;
            }
            url += "&minPrice=" + minPrice.ToString(CultureInfo.InvariantCulture);
        }

        if (txtMaxPrice.Text.Trim() != "")
        {
            if (!decimal.TryParse(txtMaxPrice.Text, out decimal maxPrice))
            {
                MessageBox.Show("Цена «до» должна быть числом");
                return;
            }
            url += "&maxPrice=" + maxPrice.ToString(CultureInfo.InvariantCulture);
        }

        lvProducts.ItemsSource = await ApiService.Get<List<ProductDto>>(url);
    }

    private async void btnFind_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnReset_Click(object sender, RoutedEventArgs e)
    {
        txtSearch.Text = "";
        txtMinPrice.Text = "";
        txtMaxPrice.Text = "";
        cbCategory.SelectedIndex = 0;
        try
        {
            await LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private ProductDto? GetSelected()
    {
        if (lvProducts.SelectedItem is ProductDto product)
            return product;

        MessageBox.Show("Выберите товар");
        return null;
    }

    private void btnDetails_Click(object sender, RoutedEventArgs e)
    {
        ProductDto? product = GetSelected();
        if (product != null)
            NavigationService.Navigate(new ProductPage(product.ID));
    }

    private void lvProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (lvProducts.SelectedItem is ProductDto product)
            NavigationService.Navigate(new ProductPage(product.ID));
    }
}
