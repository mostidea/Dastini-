using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Store : BaseAuditableEntity
    {
        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public string? PostalCode { get; set; }

        public string UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public AppUser AppUser { get; set; } // Navigasyon özelliği
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public ICollection<ModuleOfStore> ModuleOfStores { get; set; } = new List<ModuleOfStore>();
    }
}
