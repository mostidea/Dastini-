using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Category : BaseAuditableEntity
    {
        //public string Name { get; set; }
        public ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
    }
}
