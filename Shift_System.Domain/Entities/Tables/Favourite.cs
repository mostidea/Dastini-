using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Favourite : BaseAuditableEntity
    {
        public string UserId { get; set; }  // Kullanıcı ile ilişki
        public AppUser User { get; set; }

        public Guid ProductVariantId { get; set; } // Ürün ile ilişki
        public ProductVariant ProductVariant { get; set; }
    }
}
