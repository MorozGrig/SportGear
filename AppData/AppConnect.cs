using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportGear.AppData
{
    public static class AppConnect
    {
        public static SportGearDBEntities db;
        public static Users user;
        public static Carts currentCart;
    }

    public partial class Users
    {
        public bool IsAdmin => RoleId == 1;
        public bool IsClient => RoleId == 2;
        public bool IsManager => RoleId == 3;
        public string RoleName => Roles?.RoleName ?? "";
    }

    public partial class Products
    {
        public decimal FinalPrice =>
            Price - (Price * (DiscountPercent ?? 0) / 100m);

        // WPF не может найти картинку по относительному URI "/Images/..." —
        // такой путь ищет ресурс, встроенный в сборку (а папка Images в csproj
        // помечена просто как Folder, ресурсы из него не генерируются).
        // Поэтому возвращаем file:// URI на реальную папку Images рядом с exe.
        public static readonly string ImagesFolder =
            System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Images");

        private string ImageFileUri(string fileName)
        {
            try
            {
                var full = System.IO.Path.Combine(ImagesFolder, fileName);
                if (System.IO.File.Exists(full))
                    return new Uri(full).AbsoluteUri; // file:///...
            }
            catch { }
            return null;
        }

        public string DisplayPath
        {
            get
            {
                var uri = string.IsNullOrEmpty(ImagePath)
                    ? null : ImageFileUri(ImagePath);
                if (uri != null) return uri;

                // Запасной вариант: placeholder как Resource в сборке
                // (в csproj добавлен <Resource Include="Images\picture.png"/>),
                // либо заглушка, если и его нет.
                return ImageFileUri("picture.png") ?? "pack://application:,,,/Images/picture.png";
            }
        }

        public string BrandName => Brands?.BrandName ?? "";
        public string CategoryName => Categories?.CategoryName ?? "";
    }

    public partial class ProductVariants
    {
        public string SizeName => Sizes?.SizeName ?? "";
        public string ColorName => Colors?.ColorName ?? "";
        public int InStock =>
            Stock?.Sum(s => s.Quantity) ?? 0;
    }

    public partial class Orders
    {
        public decimal TotalSum =>
            OrderItems.Sum(i => i.Quantity * i.PricePerUnit);

        public string StatusName => OrderStatuses?.StatusName ?? "";
        public string ClientFio => Users?.FullName ?? "";
    }

    public partial class OrderItems
    {
        public string VariantInfo =>
            $"{ProductVariants?.Products?.Name} " +
            $"({ProductVariants?.SizeName}, {ProductVariants?.ColorName})";

        public decimal Sum => Quantity * PricePerUnit;
    }

    // --- Элемент корзины (in-memory) ---
    public class CartItem
    {
        public int VariantId { get; set; }
        public string ProductName { get; set; }
        public string SizeName { get; set; }
        public string ColorName { get; set; }
        public string SKU { get; set; }
        public int Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal Sum => Quantity * PricePerUnit;
    }

    public static class CartService
    {
        public static List<CartItem> Items { get; } = new List<CartItem>();
        public static decimal Total => Items.Sum(i => i.Sum);

        public static void Add(ProductVariants v, int qty, decimal price)
        {
            var existing = Items.FirstOrDefault(i => i.VariantId == v.VariantId);
            if (existing != null) existing.Quantity += qty;
            else
                Items.Add(new CartItem
                {
                    VariantId = v.VariantId,
                    ProductName = v.Products?.Name ?? "",
                    SizeName = v.SizeName,
                    ColorName = v.ColorName,
                    SKU = v.SKU,
                    Quantity = qty,
                    PricePerUnit = price
                });
        }
    }
}
