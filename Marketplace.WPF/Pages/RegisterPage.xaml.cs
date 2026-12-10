using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class RegisterPage : Page
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void btnRegister_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLogin.Text) || pbPassword.Password == "")
        {
            MessageBox.Show("Введите логин и пароль");
            return;
        }
        if (pbPassword.Password != pbConfirm.Password)
        {
            MessageBox.Show("Пароли не совпадают");
            return;
        }

        try
        {
            RegisterDto dto = new RegisterDto
            {
                Login = txtLogin.Text.Trim(),
                Password = pbPassword.Password,
                ConfirmPassword = pbConfirm.Password
            };
            TokenDto token = await ApiService.Post<TokenDto>("AuthReg/Register", dto);
            ApiService.SetUser(token);
            ((MainWindow)Application.Current.MainWindow).UpdateMenu();
            MessageBox.Show("Регистрация прошла успешно");
            NavigationService.Navigate(new CatalogPage());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnBack_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new LoginPage());
    }
}
