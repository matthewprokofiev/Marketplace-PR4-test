using System.Windows;
using System.Windows.Controls;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF.Pages;

public partial class LoginPage : Page
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void btnSignIn_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLogin.Text) || pbPassword.Password == "")
        {
            MessageBox.Show("Введите логин и пароль");
            return;
        }

        try
        {
            LoginDto dto = new LoginDto
            {
                Login = txtLogin.Text.Trim(),
                Password = pbPassword.Password
            };
            TokenDto token = await ApiService.Post<TokenDto>("AuthReg/Login", dto);
            ApiService.SetUser(token);
            ((MainWindow)Application.Current.MainWindow).UpdateMenu();
            NavigationService.Navigate(new CatalogPage());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnGoRegister_Click(object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new RegisterPage());
    }
}
