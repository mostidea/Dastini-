using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Address : BaseAuditableEntity
    {
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public Guid? CityId { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? CountryId { get; set; }
        public string? ZipCode { get; set; }
        //// AppUser ile ilişki
        //public string UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        //public AppUser AppUser { get; set; } // Navigasyon özelliği
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
