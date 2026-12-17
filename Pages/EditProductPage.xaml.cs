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
            }
        }

        private void btnSave_Click(object s, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out var price) || price <= 0)
            {
                MessageBox.Show("Некорректная цена");
                return;
            }

            _p.Name = txtName.Text.Trim();
            _p.Description = txtDescription.Text.Trim();
            _p.Price = price;
            _p.OldPrice = decimal.TryParse(txtOldPrice.Text, out var op) ? op : (decimal?)null;
            _p.DiscountPercent = decimal.TryParse(txtDiscount.Text, out var d) ? d : (decimal?)null;
            _p.ImagePath = txtImage.Text.Trim();

            if (cbCategory.SelectedItem is Categories c) _p.CategoryId = c.CategoryId;
            if (cbBrand.SelectedItem is Brands b) _p.BrandId = b.BrandId;

            if (_isNew)
            {
                _p.IsActive = true;
                AppConnect.db.Products.Add(_p);
            }
            AppConnect.db.SaveChanges();

            MessageBox.Show("Сохранено");
            AppFrame.main.Navigate(new AdminProductsPage());
        }

        private void btnBack_Click(object s, RoutedEventArgs e)
            => AppFrame.main.Navigate(new AdminProductsPage());
    }
}
