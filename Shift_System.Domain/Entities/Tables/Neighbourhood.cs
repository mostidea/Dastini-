using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Neighbourhood : BaseAuditableEntity
    {
        public Guid DistrictId { get; set; }
        public District District { get; set; }


        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<OrderMarket> OrderMarkets { get; set; } = new List<OrderMarket>();
    }
}
