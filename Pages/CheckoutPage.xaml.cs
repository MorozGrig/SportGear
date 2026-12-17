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
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            tbTotal.Text = $"К оплате: {CartService.Total:N2} ₽";
            cbPayment.ItemsSource = new[] { "Карта", "Наличные", "СБП" };
            cbPayment.SelectedIndex = 0;
        }

        private void btnConfirm_Click(object s, RoutedEventArgs e)
        {
            // --- Валидация полей ---
            var address = txtAddress.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Укажите адрес доставки", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtAddress.Focus();
                return;
            }
            if (address.Length < 5)
            {
                MessageBox.Show("Адрес слишком короткий, укажите город, улицу и дом",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtAddress.Focus();
                return;
            }

            if (cbPayment.SelectedItem == null)
            {
                MessageBox.Show("Выберите способ оплаты", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AppConnect.user == null)
            {
                MessageBox.Show("Войдите в систему для оформления заказа");
                AppFrame.main.Navigate(new AuthorizationPage());
                return;
            }

            if (CartService.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            try
            {
                var order = new Orders
                {
                    UserId = AppConnect.user.UserId,
                    StatusId = 1,
                    OrderDate = DateTime.Now,
                    TotalAmount = CartService.Total,
                    DeliveryAddress = address
                };
                AppConnect.db.Orders.Add(order);
                AppConnect.db.SaveChanges();

                foreach (var ci in CartService.Items)
                {
                    AppConnect.db.OrderItems.Add(new OrderItems
                    {
                        OrderId = order.OrderId,
                        VariantId = ci.VariantId,
                        Quantity = ci.Quantity,
                        PricePerUnit = ci.PricePerUnit
                    });

                    var stock = AppConnect.db.Stock
                        .FirstOrDefault(st => st.VariantId == ci.VariantId
                                           && st.Quantity >= ci.Quantity);
                    if (stock != null) stock.Quantity -= ci.Quantity;
                }

                AppConnect.db.Payments.Add(new Payments
                {
                    OrderId = order.OrderId,
                    PaymentDate = DateTime.Now,
                    Amount = CartService.Total,
                    PaymentMethod = cbPayment.SelectedItem.ToString(),
                    PaymentStatus = "Ожидает"
                });

                AppConnect.db.SaveChanges();
                CartService.Items.Clear();

                MessageBox.Show($"Заказ №{order.OrderId} оформлен!");
                AppFrame.main.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new CartPage());
    }
}
