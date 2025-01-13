namespace Shift_System.Domain.Entities.Models
{
    public class CreateAndUpdateAddressDto
    {
        public Guid Id { get; set; }
        public Guid CityId { get; set; }
        public Guid DistrictId { get; set; }
        public Guid CountryId { get; set; }
        public string? Name { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
    }
}
