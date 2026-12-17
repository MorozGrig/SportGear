using SportGear.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SportGear.Pages
{
    /// <summary>
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            Refresh();
        }

        private void Refresh()
        {
            lv.ItemsSource = null;
            lv.ItemsSource = CartService.Items;
            tbTotal.Text = $"Итого: {CartService.Total:N2} ₽";
        }

        private void btnCheckout_Click(object s, RoutedEventArgs e)
        {
            if (CartService.Items.Count == 0) return;
            if (AppConnect.user == null)
            {
                MessageBox.Show("Войдите в систему для оформления заказа");
                AppFrame.main.Navigate(new AuthorizationPage());
                return;
            }
            AppFrame.main.Navigate(new CheckoutPage());
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new ProductsPage());
    }
}