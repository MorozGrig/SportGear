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
    /// Логика взаимодействия для AdminDashboardPage.xaml
    /// </summary>
    public partial class AdminDashboardPage : Page
    {
        public AdminDashboardPage() => InitializeComponent();

        private void btnProducts_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminProductsPage());

        private void btnUsers_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminUsersPage());

        private void btnExit_Click(object s, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new AuthorizationPage());
        }
    }
}
