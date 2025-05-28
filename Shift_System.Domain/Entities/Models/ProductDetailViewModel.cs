namespace Shift_System.Domain.Entities.Models
{
  public class ProductDetailViewModel
  {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<string> Images { get; set; }
    public List<ProductVariantViewModel> Variants { get; set; }
    public List<int?> Ratings { get; set; } = new(); // mevcut
    public List<ProductFeedbackViewModel> Feedbacks { get; set; } = new(); // yeni ekle
    public decimal TotalDiscountRate { get; set; }

  }

  public class ProductFeedbackViewModel
  {
    public string FullName { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; }
    public DateTime CreatedDate { get; set; }
  }
}
