using Microsoft.AspNetCore.Identity;

namespace Shift_System.Domain.Entities.Tables
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }

        // BaseAuditableEntity özellikleri
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool Status { get; set; }
        public string Picture { get; set; } = string.Empty;

        // Relationship: One user can have many payment histories and orders
        public ICollection<PaymentHistory> Payments { get; set; } = new List<PaymentHistory>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        //public ICollection<Address>   Addresses { get; set; } = new List<Address>();
    }
}
