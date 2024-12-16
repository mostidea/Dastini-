using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Warehouse : BaseAuditableEntity
    {
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
    }
}
