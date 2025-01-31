using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductVariant : BaseAuditableEntity
    {
        public Guid ProductId { get; set; }  // Ürün ile ilişki
        public Product Product { get; set; }

        public string Size { get; set; } // Beden (S, M, L, XL, vs.)
        public string Color { get; set; } // Renk (Mavi, Kırmızı, Siyah, vs.)
        public int Stock { get; set; } = 0; // Bu beden ve renk kombinasyonu için stok miktarı
        public float Price { get; set; } // Fiyat (Eğer her varyant için fiyat farklı olabilir)

        // Opsiyonel: Eğer her varyant için ayrı bir görsel eklenirse
        public string? VariantImage { get; set; }
    }
}
