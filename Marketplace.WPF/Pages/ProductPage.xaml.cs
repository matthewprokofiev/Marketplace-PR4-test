using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class ProductPage : Page
{
    private int productId;

    public ProductPage(int productId)
    {
        InitializeComponent();
        this.productId = productId;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        spReview.Visibility = ApiService.IsLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        txtReviewHint.Visibility = ApiService.IsLoggedIn ? Visibility.Collapsed : Visibility.Visible;
        await LoadProduct();
    }

    private async Task LoadProduct()
    {
        try
        {
            gridProduct.DataContext = await ApiService.Get<ProductDto>("Product/" + productId);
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

    private void btnBack_Click(object sender, RoutedEventArgs e)
    {
        if (NavigationService.CanGoBack)
            NavigationService.GoBack();
        else
            NavigationService.Navigate(new CatalogPage());
    }
}
