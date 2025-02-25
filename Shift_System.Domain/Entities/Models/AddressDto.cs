namespace Shift_System.Domain.Entities.Models
{
    public class AddressDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string AddressLine1 { get; set; }
        public Guid CityId { get; set; }
        public Guid DistrictId { get; set; }
        public Guid NeighbourhoodId { get; set; }
        public string PostalCode { get; set; }
    }
}
