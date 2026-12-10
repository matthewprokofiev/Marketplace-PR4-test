using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class OrdersPage : Page
{
    public OrdersPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadOrders();
    }

    private async Task LoadOrders()
    {
        string sort = cbSort.SelectedIndex == 1 ? "old" : "new";
        try
        {
            dgOrders.ItemsSource = await ApiService.Get<List<OrderDto>>("Order/My?sort=" + sort);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
            await LoadOrders();
    }

    private void btnOpen_Click(object sender, RoutedEventArgs e)
    {
        if (dgOrders.SelectedItem is OrderDto order)
            NavigationService.Navigate(new OrderDetailsPage(order.ID));
        else
            MessageBox.Show("Выберите заказ");
    }

    private void dgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (dgOrders.SelectedItem is OrderDto order)
            NavigationService.Navigate(new OrderDetailsPage(order.ID));
    }
}
