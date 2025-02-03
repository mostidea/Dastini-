using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductStockOfStore : BaseAuditableEntity
    {
        public int Quantity { get; set; }

        public Guid? StoreId { get; set; }
        public Store? Store { get; set; }

        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }

        public Guid? ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }
    }
}
