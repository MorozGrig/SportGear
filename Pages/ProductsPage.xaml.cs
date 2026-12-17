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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
            => lv.ItemsSource = AppConnect.db.Products.ToList();

        private void ApplyFilter()
        {
            var q = txtSearch.Text.Trim().ToLower();
            IEnumerable<Products> query =
                AppConnect.db.Products;

            if (!string.IsNullOrEmpty(q))
                query = query.Where(p => p.Name.ToLower().Contains(q));

            var sort = (cbSort.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (sort == "Сначала дешёвые")
                query = query.OrderBy(p => p.FinalPrice);
            else if (sort == "Сначала дорогие")
                query = query.OrderByDescending(p => p.FinalPrice);

            lv.ItemsSource = query.ToList();
        }

        private void txtSearch_TextChanged(object s, TextChangedEventArgs e) => ApplyFilter();
        private void cbSort_SelectionChanged(object s, SelectionChangedEventArgs e) => ApplyFilter();

        private void lv_MouseDoubleClick(object s, MouseButtonEventArgs e)
        {
            if (lv.SelectedItem is Products p)
                AppFrame.main.Navigate(new ProductDetailsPage(p));
        }

        private void btnCart_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new CartPage());

        private void btnMyOrders_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new MyOrdersPage());

        private void btnExit_Click(object s, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new AuthorizationPage());
        }
    }
}