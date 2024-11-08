using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OrderDetail : BaseAuditableEntity
    {
        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; } // Ürün miktarı
        public decimal UnitPrice { get; set; } // Birim fiyat
    }
}
