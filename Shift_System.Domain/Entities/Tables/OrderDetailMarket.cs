using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OrderDetailMarket : BaseAuditableEntity
    {
        public Guid? OrderMarketId { get; set; }
        public OrderMarket? OrderMarket { get; set; }

        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }

        public Guid? ProductVariantId { get; set; } 
        public ProductVariant? ProductVariant { get; set; } 

        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }

    }
}
