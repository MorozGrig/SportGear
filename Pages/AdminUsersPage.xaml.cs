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
    /// Логика взаимодействия для AdminUsersPage.xaml
    /// </summary>
    public partial class AdminUsersPage : Page
    {
        public AdminUsersPage()
        {
            InitializeComponent();
            cbRole.ItemsSource = AppConnect.db.Roles.ToList();
            Load();
        }

        private void Load()
            => lv.ItemsSource = AppConnect.db.Users.ToList();

        private void btnChangeRole_Click(object s, RoutedEventArgs e)
        {
            if (!(lv.SelectedItem is Users u))
            {
                MessageBox.Show("Выберите пользователя из списка", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!(cbRole.SelectedItem is Roles r))
            {
                MessageBox.Show("Выберите роль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (AppConnect.user != null && u.UserId == AppConnect.user.UserId)
            {
                MessageBox.Show("Нельзя изменить собственную роль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                u.RoleId = r.RoleId;
                AppConnect.db.SaveChanges();
                MessageBox.Show("Роль изменена");
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminDashboardPage());
    }
}
