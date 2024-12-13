using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class PaymentMethod : BaseAuditableEntity
    {
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
