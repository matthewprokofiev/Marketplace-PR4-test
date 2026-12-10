using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class CheckoutPage : Page
{
    private List<CartItemDto> items;
    private bool fromCart;

    public CheckoutPage(List<CartItemDto> cartItems)
    {
        InitializeComponent();
        items = cartItems;
        fromCart = true;
    }

    public CheckoutPage(ProductDto product, int quantity)
    {
        InitializeComponent();
        items = new List<CartItemDto>
        {
            new CartItemDto
            {
                ProductID = product.ID,
                Name = product.Name,
                ImagePath = product.ImagePath,
                Price = product.Price,
                Quantity = quantity
            }
        };
        fromCart = false;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        dgItems.ItemsSource = items;
        decimal total = items.Sum(i => i.Sum);
        txtTotal.Text = $"Итого: {total:N2} ₽";

        if (total < DeliveryRules.MinDeliverySum)
        {
            rbDelivery.IsEnabled = false;
            txtDeliveryHint.Text = $"Доставка по адресу доступна для заказов от {DeliveryRules.MinDeliverySum:N0} ₽";
            rbPickup.IsChecked = true;
        }
        else
        {
            rbDelivery.IsEnabled = true;
            txtDeliveryHint.Text = "";
            rbDelivery.IsChecked = true;
        }

        try
        {
            cbPickupPoint.ItemsSource = await ApiService.Get<List<PickupPointDto>>("PickupPoint");
            cbPickupPoint.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void rbDeliveryType_Checked(object sender, RoutedEventArgs e)
    {
        txtAddress.IsEnabled = rbDelivery.IsChecked == true;
        cbPickupPoint.IsEnabled = rbPickup.IsChecked == true;
    }

    private async void btnConfirm_Click(object sender, RoutedEventArgs e)
    {
        int deliveryType = rbDelivery.IsChecked == true ? DeliveryRules.Delivery : DeliveryRules.Pickup;
        PickupPointDto? point = cbPickupPoint.SelectedItem as PickupPointDto;

        if (deliveryType == DeliveryRules.Delivery && string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Укажите адрес доставки");
            return;
        }
        if (deliveryType == DeliveryRules.Pickup && point == null)
        {
            MessageBox.Show("Выберите пункт выдачи");
            return;
        }

        try
        {
            int orderId;
            if (fromCart)
            {
                OrderCreateDto dto = new OrderCreateDto
                {
                    DeliveryTypeID = deliveryType,
                    DeliveryAddress = txtAddress.Text.Trim(),
                    PickupPointID = point?.ID
                };
                orderId = await ApiService.Post<int>("Order/FromCart", dto);
            }
            else
            {
                BuyNowDto dto = new BuyNowDto
                {
                    ProductID = items[0].ProductID,
                    Quantity = items[0].Quantity,
                    DeliveryTypeID = deliveryType,
                    DeliveryAddress = txtAddress.Text.Trim(),
                    PickupPointID = point?.ID
                };
                orderId = await ApiService.Post<int>("Order/BuyNow", dto);
            }

            MessageBox.Show($"Заказ №{orderId} оформлен");
            NavigationService.Navigate(new OrdersPage());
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
