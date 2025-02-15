using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Favourite : BaseAuditableEntity
    {
        public string UserId { get; set; }  // Kullanıcı ile ilişki
        public AppUser User { get; set; }

        public Guid ProductId { get; set; } // Ürün ile ilişki
        public Product Product { get; set; }
    }
}
