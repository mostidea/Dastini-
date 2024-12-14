using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Models
{
    public class CategorySubCategoryViewModel
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
    }
}
