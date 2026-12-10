using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class ProductPage : Page
{
    private int productId;
    private ProductDto? product;

    public ProductPage(int productId)
    {
        InitializeComponent();
        this.productId = productId;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        spReview.Visibility = ApiService.IsLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        txtReviewHint.Visibility = ApiService.IsLoggedIn ? Visibility.Collapsed : Visibility.Visible;
        btnDeleteReview.Visibility = ApiService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        await LoadProduct();
    }

    private async Task LoadProduct()
    {
        try
        {
            product = await ApiService.Get<ProductDto>("Product/" + productId);
            gridProduct.DataContext = product;
            lbReviews.ItemsSource = await ApiService.Get<List<ReviewDto>>("Review/Product/" + productId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnSendReview_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ReviewCreateDto dto = new ReviewCreateDto
            {
                ProductID = productId,
                Rating = cbRating.SelectedIndex + 1,
                Text = txtReview.Text.Trim()
            };
            await ApiService.Post("Review", dto);
            txtReview.Text = "";
            MessageBox.Show("Спасибо за отзыв!");
            await LoadProduct();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnDeleteReview_Click(object sender, RoutedEventArgs e)
    {
        if (lbReviews.SelectedItem is not ReviewDto review)
        {
            MessageBox.Show("Выберите отзыв");
            return;
        }
        if (MessageBox.Show("Удалить отзыв пользователя " + review.UserLogin + "?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        try
        {
            await ApiService.Delete("Review/" + review.ID);
            await LoadProduct();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private bool CheckLogin()
    {
        if (ApiService.IsLoggedIn)
            return true;

        MessageBox.Show("Сначала войдите в аккаунт");
        NavigationService.Navigate(new LoginPage());
        return false;
    }

    private int GetQuantity()
    {
        if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 0)
            return quantity;

        MessageBox.Show("Количество должно быть целым числом больше нуля");
        return 0;
    }

    private async void btnAddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckLogin())
            return;
        int quantity = GetQuantity();
        if (quantity == 0)
            return;

        try
        {
            await ApiService.Post("Cart", new CartAddDto { ProductID = productId, Quantity = quantity });
            MessageBox.Show("Товар добавлен в корзину");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnBuyNow_Click(object sender, RoutedEventArgs e)
    {
        if (product == null || !CheckLogin())
            return;
        int quantity = GetQuantity();
        if (quantity == 0)
            return;

        if (!product.IsAvailable || product.StockQuantity < quantity)
        {
            MessageBox.Show("Товар недоступен в таком количестве");
            return;
        }
        NavigationService.Navigate(new CheckoutPage(product, quantity));
    }

    private async void btnAddToFavorite_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckLogin())
            return;

        try
        {
            await ApiService.Post("Favorite/" + productId);
            MessageBox.Show("Товар добавлен в избранное");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnBack_Click(object sender, RoutedEventArgs e)
    {
        if (NavigationService.CanGoBack)
            NavigationService.GoBack();
        else
            NavigationService.Navigate(new CatalogPage());
    }
}
