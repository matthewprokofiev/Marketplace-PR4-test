using System.IO;
using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class AdminPage : Page
{
    private int selectedProductId = 0;

    public AdminPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        if (Directory.Exists(folder))
            cbImage.ItemsSource = Directory.GetFiles(folder).Select(f => Path.GetFileName(f)).OrderBy(f => f).ToList();

        await LoadAll();
    }

    private async Task LoadAll()
    {
        try
        {
            List<CategoryDto> categories = await ApiService.Get<List<CategoryDto>>("Category");
            dgCategories.ItemsSource = categories;
            cbProductCategory.ItemsSource = categories;
            dgProducts.ItemsSource = await ApiService.Get<List<ProductDto>>("Product");
            dgPickupPoints.ItemsSource = await ApiService.Get<List<PickupPointDto>>("PickupPoint/All");
            dgAllOrders.ItemsSource = await ApiService.Get<List<OrderDto>>("Order");
            if (cbStatus.ItemsSource == null)
                cbStatus.ItemsSource = await ApiService.Get<List<OrderStatusDto>>("Order/Statuses");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgProducts.SelectedItem is not ProductDto product)
            return;

        selectedProductId = product.ID;
        txtProductMode.Text = "Редактирование товара №" + product.ID;
        txtName.Text = product.Name;
        txtDescription.Text = product.Description;
        txtPrice.Text = product.Price.ToString();
        cbProductCategory.SelectedValue = product.CategoryID;
        txtStock.Text = product.StockQuantity.ToString();
        txtPack.Text = product.PackQuantity?.ToString() ?? "";
        cbImage.SelectedItem = product.ImagePath;
        chkAvailable.IsChecked = product.IsAvailable;
    }

    private void ClearProductForm()
    {
        selectedProductId = 0;
        dgProducts.SelectedItem = null;
        txtProductMode.Text = "Новый товар";
        txtName.Text = "";
        txtDescription.Text = "";
        txtPrice.Text = "";
        cbProductCategory.SelectedIndex = -1;
        txtStock.Text = "";
        txtPack.Text = "";
        cbImage.SelectedIndex = -1;
        chkAvailable.IsChecked = true;
    }

    private void btnNewProduct_Click(object sender, RoutedEventArgs e)
    {
        ClearProductForm();
    }

    private async void btnSaveProduct_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Введите название товара");
            return;
        }
        if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
        {
            MessageBox.Show("Цена должна быть неотрицательным числом");
            return;
        }
        if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
        {
            MessageBox.Show("Количество на складе должно быть целым неотрицательным числом");
            return;
        }
        int? pack = null;
        if (txtPack.Text.Trim() != "")
        {
            if (!int.TryParse(txtPack.Text, out int packValue) || packValue <= 0)
            {
                MessageBox.Show("Количество в упаковке должно быть целым числом больше нуля");
                return;
            }
            pack = packValue;
        }
        if (cbProductCategory.SelectedItem is not CategoryDto category)
        {
            MessageBox.Show("Выберите категорию");
            return;
        }

        ProductSaveDto dto = new ProductSaveDto
        {
            Name = txtName.Text.Trim(),
            Description = txtDescription.Text.Trim(),
            Price = price,
            CategoryID = category.ID,
            ImagePath = cbImage.SelectedItem as string,
            StockQuantity = stock,
            PackQuantity = pack,
            IsAvailable = chkAvailable.IsChecked == true
        };

        try
        {
            if (selectedProductId == 0)
            {
                await ApiService.Post("Product", dto);
                ClearProductForm();
            }
            else
            {
                await ApiService.Put("Product/" + selectedProductId, dto);
            }
            MessageBox.Show("Товар сохранён");
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void dgCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgCategories.SelectedItem is CategoryDto category)
            txtCategoryName.Text = category.Name;
    }

    private async void btnAddCategory_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await ApiService.Post("Category", new CategoryDto { Name = txtCategoryName.Text.Trim() });
            MessageBox.Show("Категория добавлена");
            txtCategoryName.Text = "";
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnSaveCategory_Click(object sender, RoutedEventArgs e)
    {
        if (dgCategories.SelectedItem is not CategoryDto category)
        {
            MessageBox.Show("Выберите категорию");
            return;
        }

        try
        {
            await ApiService.Put("Category/" + category.ID, new CategoryDto { ID = category.ID, Name = txtCategoryName.Text.Trim() });
            MessageBox.Show("Категория сохранена");
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void dgPickupPoints_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgPickupPoints.SelectedItem is PickupPointDto point)
        {
            txtPickupAddress.Text = point.Address;
            chkPickupActive.IsChecked = point.IsActive;
        }
    }

    private async void btnAddPickup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            PickupPointDto dto = new PickupPointDto
            {
                Address = txtPickupAddress.Text.Trim(),
                IsActive = chkPickupActive.IsChecked == true
            };
            await ApiService.Post("PickupPoint", dto);
            MessageBox.Show("ПВЗ добавлен");
            txtPickupAddress.Text = "";
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnSavePickup_Click(object sender, RoutedEventArgs e)
    {
        if (dgPickupPoints.SelectedItem is not PickupPointDto point)
        {
            MessageBox.Show("Выберите ПВЗ");
            return;
        }

        try
        {
            PickupPointDto dto = new PickupPointDto
            {
                ID = point.ID,
                Address = txtPickupAddress.Text.Trim(),
                IsActive = chkPickupActive.IsChecked == true
            };
            await ApiService.Put("PickupPoint/" + point.ID, dto);
            MessageBox.Show("ПВЗ сохранён");
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void dgAllOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgAllOrders.SelectedItem is OrderDto order)
            cbStatus.SelectedValue = order.StatusID;
    }

    private async void btnChangeStatus_Click(object sender, RoutedEventArgs e)
    {
        if (dgAllOrders.SelectedItem is not OrderDto order)
        {
            MessageBox.Show("Выберите заказ");
            return;
        }
        if (cbStatus.SelectedItem is not OrderStatusDto status)
        {
            MessageBox.Show("Выберите статус");
            return;
        }

        try
        {
            await ApiService.Patch($"Order/{order.ID}/Status?statusId={status.ID}");
            MessageBox.Show("Статус заказа изменён");
            await LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnOpenOrder_Click(object sender, RoutedEventArgs e)
    {
        if (dgAllOrders.SelectedItem is OrderDto order)
            NavigationService.Navigate(new OrderDetailsPage(order.ID));
        else
            MessageBox.Show("Выберите заказ");
    }
}
