using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Store : BaseAuditableEntity
    {
        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public string? PostalCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string UserId { get; set; }
        public AppUser AppUser { get; set; }
                public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ModuleOfStore> ModuleOfStores { get; set; } = new List<ModuleOfStore>();
        public ICollection<ConfigsOfStore> ConfigsOfStores { get; set; } = new List<ConfigsOfStore>();
        public ICollection<ProductStockOfStore>  ProductStockOfStores{ get; set; } = new List<ProductStockOfStore>();
    }
}
