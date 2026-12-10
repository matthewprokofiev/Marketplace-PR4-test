using System.Windows;
using Marketplace.WPF.Pages;

namespace Marketplace.WPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        UpdateMenu();
        frmMain.Navigate(new CatalogPage());
    }

    public void UpdateMenu()
    {
        bool loggedIn = ApiService.IsLoggedIn;
        txtUser.Text = loggedIn ? ApiService.Login : "Гость";
        btnLogin.Visibility = loggedIn ? Visibility.Collapsed : Visibility.Visible;
        btnLogout.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
        btnFavorites.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
        btnCart.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
        btnOrders.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
        btnAdmin.Visibility = ApiService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
    }

    private void btnCatalog_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new CatalogPage());
    }

    private void btnFavorites_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new FavoritesPage());
    }

    private void btnCart_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new CartPage());
    }

    private void btnOrders_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new OrdersPage());
    }

    private void btnAdmin_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new AdminPage());
    }

    private void btnLogin_Click(object sender, RoutedEventArgs e)
    {
        frmMain.Navigate(new LoginPage());
    }

    private void btnLogout_Click(object sender, RoutedEventArgs e)
    {
        ApiService.Logout();
        UpdateMenu();
        frmMain.Navigate(new CatalogPage());
    }
}
