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
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Products _p;
        private bool _isNew;

        public EditProductPage(Products p)
        {
            InitializeComponent();
            _isNew = p == null;
            _p = p ?? new Products { IsActive = true };

            tbTitle.Text = _isNew ? "Новый товар" : $"Редактирование: {p.Name}";
            cbCategory.ItemsSource = AppConnect.db.Categories.ToList();
            cbBrand.ItemsSource = AppConnect.db.Brands.ToList();

            if (!_isNew)
            {
                txtName.Text = p.Name;
                txtDescription.Text = p.Description ?? "";
                txtPrice.Text = p.Price.ToString();
                txtOldPrice.Text = p.OldPrice?.ToString() ?? "";
                txtDiscount.Text = p.DiscountPercent?.ToString() ?? "0";
                txtImage.Text = p.ImagePath ?? "";
                cbCategory.SelectedItem = p.Categories;
                cbBrand.SelectedItem = p.Brands;

                // Показываем текущее изображение, если оно существует
                try
                {
                    var imgPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "Images",
                        p.ImagePath ?? "");
                    if (!string.IsNullOrEmpty(p.ImagePath) &&
                        System.IO.File.Exists(imgPath))
                        imgPreview.Source = new BitmapImage(new Uri(imgPath));
                }
                catch { }
            }
        }

        private void btnSave_Click(object s, RoutedEventArgs e)
        {
            // --- Валидация всех полей ---
            var name = txtName.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }
            if (name.Length < 2 || name.Length > 100)
            {
                MessageBox.Show("Название должно быть от 2 до 100 символов",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            var description = txtDescription.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Введите описание товара", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDescription.Focus();
                return;
            }
            if (description.Length > 500)
            {
                MessageBox.Show("Описание не должно превышать 500 символов",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDescription.Focus();
                return;
            }

            if (!(cbCategory.SelectedItem is Categories cat))
            {
                MessageBox.Show("Выберите категорию", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cbCategory.Focus();
                return;
            }
            if (!(cbBrand.SelectedItem is Brands brand))
            {
                MessageBox.Show("Выберите бренд", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cbBrand.Focus();
                return;
            }

            if (!AppData.Validation.TryDecimal(txtPrice.Text, out var price, 0.01m, 10_000_000m))
            {
                MessageBox.Show("Некорректная цена. Укажите число больше 0",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return;
            }

            decimal? oldPrice = null;
            if (!string.IsNullOrWhiteSpace(txtOldPrice.Text))
            {
                if (!AppData.Validation.TryDecimal(txtOldPrice.Text, out var op, 0.01m, 10_000_000m))
                {
                    MessageBox.Show("Некорректная старая цена",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtOldPrice.Focus();
                    return;
                }
                if (op <= price)
                {
                    MessageBox.Show("Старая цена должна быть больше текущей",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtOldPrice.Focus();
                    return;
                }
                oldPrice = op;
            }

            decimal? discount = null;
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                if (!AppData.Validation.TryDecimal(txtDiscount.Text, out var d, 0m, 95m))
                {
                    MessageBox.Show("Скидка должна быть от 0 до 95 %",
                        "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDiscount.Focus();
                    return;
                }
                discount = d;
            }

            _p.Name = name;
            _p.Description = description;
            _p.Price = price;
            _p.OldPrice = oldPrice;
            _p.DiscountPercent = discount;
            _p.ImagePath = txtImage.Text?.Trim() ?? "";
            _p.CategoryId = cat.CategoryId;
            _p.BrandId = brand.BrandId;

            if (_isNew)
            {
                _p.IsActive = true;
                AppConnect.db.Products.Add(_p);
            }

            try
            {
                AppConnect.db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Сохранено");
            AppFrame.main.Navigate(new AdminProductsPage());
        }

        // --- Загрузка картинки через OpenFileDialog ---
        private void btnSelectImage_Click(object s, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|" +
                         "*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*",
                CheckFileExists = true
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                // Проверяем, что файл действительно является изображением
                using (var fs = System.IO.File.OpenRead(dlg.FileName))
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.StreamSource = fs;
                    bmp.EndInit();
                    bmp.Freeze();
                }

                var imagesDir = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Images");
                System.IO.Directory.CreateDirectory(imagesDir);

                var ext = System.IO.Path.GetExtension(dlg.FileName).ToLowerInvariant();
                var fileName = Guid.NewGuid().ToString("N") + ext;
                var destPath = System.IO.Path.Combine(imagesDir, fileName);

                System.IO.File.Copy(dlg.FileName, destPath, overwrite: true);

                txtImage.Text = fileName;

                // Предпросмотр выбранного изображения
                imgPreview.Source = new BitmapImage(new Uri(destPath));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить изображение: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminProductsPage());
    }
}
