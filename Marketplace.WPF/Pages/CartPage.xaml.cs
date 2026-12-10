using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class CartPage : Page
{
    private List<CartItemDto> items = new List<CartItemDto>();

    public CartPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadCart(null);
    }

    private async Task LoadCart(int? selectedProductId)
    {
        try
        {
            items = await ApiService.Get<List<CartItemDto>>("Cart");
            dgCart.ItemsSource = items;
            txtTotal.Text = $"Итого: {items.Sum(i => i.Sum):N2} ₽";
            dgCart.SelectedItem = items.FirstOrDefault(i => i.ProductID == selectedProductId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async Task ChangeQuantity(int delta)
    {
        if (dgCart.SelectedItem is not CartItemDto item)
        {
            MessageBox.Show("Выберите товар");
            return;
        }

        int quantity = item.Quantity + delta;
        try
        {
            if (quantity <= 0)
                await ApiService.Delete("Cart/" + item.ProductID);
            else
                await ApiService.Put($"Cart/{item.ProductID}?quantity={quantity}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        await LoadCart(item.ProductID);
    }

    private async void btnPlus_Click(object sender, RoutedEventArgs e)
    {
        await ChangeQuantity(1);
    }

    private async void btnMinus_Click(object sender, RoutedEventArgs e)
    {
        await ChangeQuantity(-1);
    }

    private async void btnRemove_Click(object sender, RoutedEventArgs e)
    {
        if (dgCart.SelectedItem is not CartItemDto item)
        {
            MessageBox.Show("Выберите товар");
            return;
        }

        try
        {
            await ApiService.Delete("Cart/" + item.ProductID);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
        await LoadCart(null);
    }

    private void btnCheckout_Click(object sender, RoutedEventArgs e)
    {
        if (items.Count == 0)
        {
            MessageBox.Show("Корзина пуста");
            return;
        }
        NavigationService.Navigate(new CheckoutPage(items));
    }
}
