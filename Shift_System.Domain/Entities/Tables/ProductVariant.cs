using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductVariant : BaseAuditableEntity
    {
        public Guid ProductId { get; set; }  // Ürün ile ilişki
        public Product Product { get; set; }
        public int? Discount { get; set; } = 0;
        public string? Code { get; set; } // Beden (S, M, L, XL, vs.)
        public string? Size { get; set; } // Beden (S, M, L, XL, vs.)
        public string? Color { get; set; } // Renk (Mavi, Kırmızı, Siyah, vs.)
        public int? Stock { get; set; } = 0; // Bu beden ve renk kombinasyonu için stok miktarı
        public float Price { get; set; } // Fiyat (Eğer her varyant için fiyat farklı olabilir)

        // 📌 Her varyantın kendi barkodu ve QR kodu olacak
        public string Barcode { get; set; } = string.Empty;
        public string BarcodeImage { get; set; } = string.Empty;

        public string QRCode { get; set; } = string.Empty;
        public string QRCodeImage { get; set; } = string.Empty;

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<OrderDetailMarket>  OrderDetailMarkets { get; set; } = new List<OrderDetailMarket>();
        public ICollection<ProductStockOfStore> ProductStockOfStores { get; set; } = new List<ProductStockOfStore>();
        public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();

    }
}
