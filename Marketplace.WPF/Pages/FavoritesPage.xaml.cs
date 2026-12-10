using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class FavoritesPage : Page
{
    public FavoritesPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadFavorites();
    }

    private async Task LoadFavorites()
    {
        try
        {
            dgFavorites.ItemsSource = await ApiService.Get<List<ProductDto>>("Favorite");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private ProductDto? GetSelected()
    {
        if (dgFavorites.SelectedItem is ProductDto product)
            return product;

        MessageBox.Show("Выберите товар");
        return null;
    }

    private async void btnToCart_Click(object sender, RoutedEventArgs e)
    {
        ProductDto? product = GetSelected();
        if (product == null)
            return;

        try
        {
            await ApiService.Post("Cart", new CartAddDto { ProductID = product.ID, Quantity = 1 });
            await ApiService.Delete("Favorite/" + product.ID);
            MessageBox.Show("Товар перенесён в корзину");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        await LoadFavorites();
    }

    private async void btnRemove_Click(object sender, RoutedEventArgs e)
    {
        ProductDto? product = GetSelected();
        if (product == null)
            return;

        try
        {
            await ApiService.Delete("Favorite/" + product.ID);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        await LoadFavorites();
    }

    private void btnDetails_Click(object sender, RoutedEventArgs e)
    {
        ProductDto? product = GetSelected();
        if (product != null)
            NavigationService.Navigate(new ProductPage(product.ID));
    }

    private void dgFavorites_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (dgFavorites.SelectedItem is ProductDto product)
            NavigationService.Navigate(new ProductPage(product.ID));
    }
}
