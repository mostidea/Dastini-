using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Store : BaseAuditableEntity
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }



        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public string? PostalCode { get; set; }
        public string? PhoneNumber { get; set; }



        public Guid? CityId { get; set; }
        public City? City { get; set; }



        public Guid? DistrictId { get; set; }
        public District? District { get; set; }



        public Guid? NeighbourhoodId { get; set; }
        public Neighbourhood? Neighbourhood { get; set; }



        public string? Address { get; set; }
        public string UserId { get; set; }
        public AppUser AppUser { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<OrderMarket> OrderMarkets { get; set; } = new List<OrderMarket>();
        public ICollection<ModuleOfStore> ModuleOfStores { get; set; } = new List<ModuleOfStore>();
        public ICollection<ProductStockOfStore> ProductStockOfStores { get; set; } = new List<ProductStockOfStore>();
    }
}
