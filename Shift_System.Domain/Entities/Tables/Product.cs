using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Product : BaseAuditableEntity
    {
        //public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public float Price { get; set; }

        // SubCategory ile ilişki
        public Guid SubCategoryId { get; set; }
        public SubCategory? SubCategory { get; set; }

        // ProductImages ile ilişki
        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        // OrderDetail ile ilişki
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
