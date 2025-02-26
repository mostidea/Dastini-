using Microsoft.AspNetCore.Identity;

namespace Shift_System.Domain.Entities.Models
{
    public class CreateUserViewModel
    {
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public List<IdentityRole>? Roles { get; set; }
        public string? RoleName { get; set; }
        public bool? IsStore { get; set; }
        public string? StorePhone { get; set; }
        public string? StoreName { get; set; }
        public Guid? CityId { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? NeighbourhoodId { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? TaxOffice { get; set; }
        public string? TaxNumber { get; set; }
    }
}
