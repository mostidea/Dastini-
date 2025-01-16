using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OperationType : BaseAuditableEntity
    {
        public ICollection<UserLog> UserLogs { get; set; } = new List<UserLog>();
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    }
}
