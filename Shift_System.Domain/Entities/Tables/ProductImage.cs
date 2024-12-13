using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ProductImage : BaseAuditableEntity
    {
        public string? ImageUrl { get; set; }
        public bool? Showcase { get; set; }

        // Product ile ilişki
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
