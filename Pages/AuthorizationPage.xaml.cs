using SportGear.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var email = txtEmail.Text?.Trim() ?? "";
            var pass = pbPassword.Password ?? "";

            // --- Валидация полей ---
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Введите e-mail", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }
            if (!AppData.Validation.IsEmail(email))
            {
                MessageBox.Show("Некорректный формат e-mail", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }
            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите пароль", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                pbPassword.Focus();
                return;
            }

            var hash = Hash(pass);

            var u = AppConnect.db.Users
                .FirstOrDefault(x => x.Email == email && x.PasswordHash == hash);

            if (u == null) { MessageBox.Show("Неверный e-mail или пароль"); return; }

            AppConnect.user = u;
            NavigateByRole(u);
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
            => AppFrame.main.Navigate(new RegistrationPage());

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.user = null;
            AppFrame.main.Navigate(new ProductsPage());
        }

        private void NavigateByRole(Users u)
        {
            if (u.IsAdmin) AppFrame.main.Navigate(new AdminDashboardPage());
            else if (u.IsManager) AppFrame.main.Navigate(new ManagerOrdersPage());
            else AppFrame.main.Navigate(new ProductsPage());
        }

        private static string Hash(string s)
        {
            var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
            return Convert.ToBase64String(bytes);
        }
    }
}
