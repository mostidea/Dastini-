using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class City : BaseAuditableEntity
    {
        public ICollection<Store> Stores { get; set; } = new List<Store>();
        public ICollection<District> Districts { get; set; } = new List<District>();
        public ICollection<OrderMarket> OrdersMarkets { get; set; } = new List<OrderMarket>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
