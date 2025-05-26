using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class Product : BaseAuditableEntity
  {
    public int? Discount { get; set; }

    // SubCategory ile ilişki
    public Guid SubCategoryId { get; set; }
    public SubCategory? SubCategory { get; set; }

    // SubCategory ile ilişki
    public Guid BrandId { get; set; }
    public Brand? Brand { get; set; }

    // ProductImages ile ilişki
    public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    // OrderDetail ile ilişki
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<OrderDetailMarket> OrderDetailMarkets { get; set; } = new List<OrderDetailMarket>();
    public ICollection<ProductStockOfStore> ProductStockOfStores { get; set; } = new List<ProductStockOfStore>();
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<ProductFeedback> ProductFeedbacks { get; set; } = new List<ProductFeedback>();

  }
}
