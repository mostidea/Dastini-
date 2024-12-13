using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class SubCategory : BaseAuditableEntity
    {
        //public string Name { get; set; }

        // Category ile ilişki
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
