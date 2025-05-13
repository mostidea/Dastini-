using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class Campaign : BaseAuditableEntity
  {
    public string? Name { get; set; }
    public string? ImageUrl { get; set; }
    public int DiscountRate { get; set; }

    public Guid? SubCategoryId { get; set; }
    public SubCategory? SubCategory { get; set; }


    public Guid? BrandId { get; set; }
    public Brand? Brand { get; set; }
  }
}
