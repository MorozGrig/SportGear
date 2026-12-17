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
    /// Логика взаимодействия для MyOrdersPage.xaml
    /// </summary>
    public partial class MyOrdersPage : Page
    {
        public MyOrdersPage()
        {
            InitializeComponent();
            if (AppConnect.user != null)
                lv.ItemsSource = AppConnect.db.Orders
                    .Where(o => o.UserId == AppConnect.user.UserId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            else
                MessageBox.Show("Войдите в систему, чтобы просмотреть заказы");
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new ProductsPage());
    }
}
