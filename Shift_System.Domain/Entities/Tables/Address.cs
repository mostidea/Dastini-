using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Address : BaseAuditableEntity
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }



        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }


        public Guid? CityId { get; set; }
        public City? City { get; set; }


        public Guid? DistrictId { get; set; }
        public District? District { get; set; }


        public Guid? NeighbourhoodId { get; set; }
        public Neighbourhood? Neighbourhood { get; set; }


        public string? AddressLine1 { get; set; }
        public string? PostalCode { get; set; }


        public ICollection<OrderMarket> OrdersMarkets { get; set; } = new List<OrderMarket>();

    }
}
