using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Warehouse : BaseAuditableEntity
    {

        // ProductStock ile ilişki
        public ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
    }
}
