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
    /// Логика взаимодействия для ProductDetailsPage.xaml
    /// </summary>
    public partial class ProductDetailsPage : Page
    {
        private Products _p;
        public ProductDetailsPage(Products p)
        {
            InitializeComponent();
            _p = p;

            tbName.Text = p.Name;
            tbDescription.Text = p.Description ?? "";
            tbPrice.Text = $"{p.FinalPrice:N2} ₽" +
                (p.DiscountPercent > 0 ? $" (скидка {p.DiscountPercent}%)" : "");

            try
            {
                img.Source = new BitmapImage(
                    new Uri(p.DisplayPath, UriKind.RelativeOrAbsolute));
            }
            catch { }

            var variants = AppConnect.db.ProductVariants
                .Where(v => v.ProductId == p.ProductId).ToList();

            cbSize.ItemsSource = variants
                .Select(v => v.Sizes).Where(s => s != null)
                .GroupBy(s => s.SizeId).Select(g => g.First()).ToList();
            cbColor.ItemsSource = variants
                .Select(v => v.Colors).Where(c => c != null)
                .GroupBy(c => c.ColorId).Select(g => g.First()).ToList();
        }

        private void btnAdd_Click(object s, RoutedEventArgs e)
        {
            // --- Валидация выбора и количества ---
            var size = cbSize.SelectedItem as Sizes;
            var color = cbColor.SelectedItem as AppData.Colors;
            if (size == null || color == null)
            {
                MessageBox.Show("Выберите размер и цвет", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(tbQty.Text?.Trim(), out int q) || q <= 0)
            {
                MessageBox.Show("Укажите корректное количество (целое число больше 0)",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                tbQty.Focus();
                return;
            }
            if (q > 100)
            {
                MessageBox.Show("Нельзя добавить более 100 штук за раз",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                tbQty.Focus();
                return;
            }

            var variant = AppConnect.db.ProductVariants
                .FirstOrDefault(v => v.ProductId == _p.ProductId
                                  && v.SizeId == size.SizeId
                                  && v.ColorId == color.ColorId);
            if (variant == null) { MessageBox.Show("Такой вариант не найден"); return; }

            var stock = variant.Stock?.Sum(x => x.Quantity) ?? 0;
            if (q > stock) { MessageBox.Show($"На складе только {stock} шт."); return; }

            CartService.Add(variant, q, _p.FinalPrice);
            MessageBox.Show("Добавлено в корзину");
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new ProductsPage());
    }
}
