namespace Shift_System.Domain.Entities.Models
{
    public class UpdateStoreDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PostalCode { get; set; }
        public string TaxNumber { get; set; }
        public string TaxOffice { get; set; }
        public string PhoneNumber { get; set; }
    }
}
