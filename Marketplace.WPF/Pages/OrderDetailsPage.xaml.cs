using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class OrderDetailsPage : Page
{
    private int orderId;

    public OrderDetailsPage(int orderId)
    {
        InitializeComponent();
        this.orderId = orderId;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            DataContext = await ApiService.Get<OrderDto>("Order/" + orderId);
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
    }
}
