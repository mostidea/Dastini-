using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Slider : BaseAuditableEntity
    {
        public Guid? BannerId { get; set; } // Nullable foreign key
                                            // Navigation property
        public Banner? Banner { get; set; }
        public string? ImageUrl { get; set; }
    }
}
