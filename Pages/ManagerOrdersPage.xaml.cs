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
    /// Логика взаимодействия для ManagerOrdersPage.xaml
    /// </summary>
    public partial class ManagerOrdersPage : Page
    {
        public ManagerOrdersPage()
        {
            InitializeComponent();
            cbStatus.ItemsSource = AppConnect.db.OrderStatuses.ToList();
            Load();
        }

        private void Load()
            => lv.ItemsSource = AppConnect.db.Orders
                .OrderByDescending(o => o.OrderDate).ToList();

        private void btnChangeStatus_Click(object s, RoutedEventArgs e)
        {
            if (!(lv.SelectedItem is Orders o)) return;
            if (!(cbStatus.SelectedItem is OrderStatuses st)) return;
            o.StatusId = st.StatusId;
            AppConnect.db.SaveChanges();
            MessageBox.Show("Статус обновлён");
            Load();
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new AuthorizationPage());
        }
    }
}
