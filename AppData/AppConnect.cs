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

        public string DisplayPath =>
            string.IsNullOrEmpty(ImagePath)
                ? "/Images/picture.png"
                : $"/Images/{ImagePath}";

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
