using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OperationType : BaseAuditableEntity
    {
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<OrderMarket>  OrderMarkets { get; set; } = new List<OrderMarket>();
        public ICollection<UserLog> UserLogs { get; set; } = new List<UserLog>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<ModuleOfStore> ModuleOfStores{ get; set; } = new List<ModuleOfStore>();

    }
}
