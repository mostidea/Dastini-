using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductStock : BaseAuditableEntity
    {
        public Guid ProductId { get; set; }
        public Product? Product { get; set; } // Product ile ilişki

        public Guid WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; } // Warehouse ile ilişki

        public int Quantity { get; set; } // Stok miktarı
    }
}
