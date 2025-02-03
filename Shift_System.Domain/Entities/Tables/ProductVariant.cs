using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductVariant : BaseAuditableEntity
    {
        public Guid ProductId { get; set; }  // Ürün ile ilişki
        public Product Product { get; set; }

        public string? Size { get; set; } // Beden (S, M, L, XL, vs.)
        public string? Color { get; set; } // Renk (Mavi, Kırmızı, Siyah, vs.)
        public int? Stock { get; set; } = 0; // Bu beden ve renk kombinasyonu için stok miktarı
        public float Price { get; set; } // Fiyat (Eğer her varyant için fiyat farklı olabilir)

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ProductStockOfStore> ProductStockOfStores { get; set; } = new List<ProductStockOfStore>();

    }
}
