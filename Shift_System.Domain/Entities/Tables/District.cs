using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class District : BaseAuditableEntity
    {
        public Guid CityId { get; set; }
        public City City { get; set; }

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<OrderMarket> OrderMarkets { get; set; } = new List<OrderMarket>();
        public ICollection<Neighbourhood>  Neighbourhoods { get; set; } = new List<Neighbourhood>();
        public ICollection<Store>   Stores { get; set; } = new List<Store>();
    }
}
