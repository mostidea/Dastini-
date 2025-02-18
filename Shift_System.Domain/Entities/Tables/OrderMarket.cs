using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OrderMarket : BaseAuditableEntity
    {
        public bool? IsMarket { get; set; }
        public string? TrackingNumber { get; set; }

        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }


        public Guid? AddressId { get; set; }
        public Address? Address { get; set; }
    }
}
