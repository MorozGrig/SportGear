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
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                pbPassword.Password.Length < 4)
            {
                MessageBox.Show("Заполните все поля (пароль ≥ 4 символов)");
                return;
            }

            if (AppConnect.db.Users.Any(u => u.Email == txtEmail.Text.Trim()))
            {
                MessageBox.Show("Пользователь с таким e-mail уже существует");
                return;
            }

            var user = new Users
            {
                RoleId = 2, // Клиент
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                PasswordHash = Hash(pbPassword.Password),
                RegistrationDate = DateTime.Now
            };

            AppConnect.db.Users.Add(user);
            AppConnect.db.SaveChanges();

            MessageBox.Show("Регистрация успешна! Войдите в систему.");
            AppFrame.main.Navigate(new AuthorizationPage());
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AuthorizationPage());

        private static string Hash(string s)
        {
            var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(s)));
        }
    }
}