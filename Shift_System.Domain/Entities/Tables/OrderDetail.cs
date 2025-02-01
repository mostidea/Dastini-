using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OrderDetail : BaseAuditableEntity
    {
        public Guid? OrderId { get; set; }
        public Order? Order { get; set; }
        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }

        public Guid? ProductVariantId { get; set; } // Yeni eklenen alan
        public ProductVariant? ProductVariant { get; set; } // Ürün vary


        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
    }
}


