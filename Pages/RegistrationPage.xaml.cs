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
            var fullName = txtFullName.Text?.Trim() ?? "";
            var email = txtEmail.Text?.Trim() ?? "";
            var phone = txtPhone.Text?.Trim() ?? "";
            var password = pbPassword.Password ?? "";

            // --- Валидация всех полей ---
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Введите ФИО", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            if (!AppData.Validation.IsFullName(fullName))
            {
                MessageBox.Show(
                    "ФИО должно содержать только буквы (кириллица/латиница), " +
                    "дефисы и пробелы, минимум 3 символа",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Введите e-mail", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }
            if (!AppData.Validation.IsEmail(email))
            {
                MessageBox.Show(
                    "Некорректный e-mail. Пример: user@example.com",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }
            if (!AppData.Validation.IsPhone(phone))
            {
                MessageBox.Show(
                    "Некорректный номер телефона. Допускается 10–15 цифр, " +
                    "например: +7 (999) 123-45-67",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать не менее 4 символов",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                pbPassword.Focus();
                return;
            }
            if (password.All(char.IsDigit))
            {
                MessageBox.Show("Пароль не может состоять только из цифр",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                pbPassword.Focus();
                return;
            }

            if (AppConnect.db.Users.Any(u => u.Email == email))
            {
                MessageBox.Show("Пользователь с таким e-mail уже существует");
                txtEmail.Focus();
                return;
            }

            var user = new Users
            {
                RoleId = 2, // Клиент
                FullName = fullName,
                Email = email,
                Phone = phone,
                PasswordHash = Hash(password),
                RegistrationDate = DateTime.Now
            };

            try
            {
                AppConnect.db.Users.Add(user);
                AppConnect.db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения пользователя: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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