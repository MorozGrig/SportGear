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
    /// Логика взаимодействия для AdminProductsPage.xaml
    /// </summary>
    public partial class AdminProductsPage : Page
    {
        public AdminProductsPage()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
            => lv.ItemsSource = AppConnect.db.Products.ToList();

        private void btnAdd_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new EditProductPage(null));

        private void btnEdit_Click(object s, RoutedEventArgs e)
        {
            if (lv.SelectedItem is Products p)
                AppFrame.main.Navigate(new EditProductPage(p));
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminDashboardPage());
    }
}
