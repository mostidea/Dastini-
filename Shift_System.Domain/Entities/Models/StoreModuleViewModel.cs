namespace Shift_System.Domain.Entities.Models
{
    public class StoreModuleViewModel
    {
        public Guid? Id { get; set; }
        public string? StoreName { get; set; }
        public string? TaxOffice { get; set; }
        public string? TaxNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
        public Dictionary<string, bool>? ModuleStatuses { get; set; } // Modül Adı ve Durumu
    }
}
