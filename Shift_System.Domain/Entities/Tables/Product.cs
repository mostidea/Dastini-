using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Product : BaseAuditableEntity
    {
        public string? QRCodeImage { get; set; } // QR kod resmi için Base64 formatında bir alan
        public string? BarcodeImage { get; set; } // QR kod resmi için Base64 formatında bir alan

        public string? Code { get; set; }
        public int? Discount { get; set; } = 0;
        public int? Stock { get; set; } = 0;
        public float Price { get; set; }

        // SubCategory ile ilişki
        public Guid SubCategoryId { get; set; }
        public SubCategory? SubCategory { get; set; }

        // ProductImages ile ilişki
        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        // OrderDetail ile ilişki
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ProductStockOfStore> ProductStockOfStores { get; set; } = new List<ProductStockOfStore>();
        public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    }
}
