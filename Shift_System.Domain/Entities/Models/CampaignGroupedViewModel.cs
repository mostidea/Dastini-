using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Domain.Entities.Models
{
  public class CampaignGroupedViewModel
  {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public int DiscountRate { get; set; }
    public List<string> SubCategoryNames { get; set; }
  }
  public class BestSellingProductViewModel
  {
    public Product Product { get; set; }
    public int TotalSold { get; set; }
  }

  public class CampaignAndBestSellerViewModel
  {
    public List<CampaignGroupedViewModel> Campaigns { get; set; }
    public List<BestSellingProductViewModel> BestSellingProducts { get; set; }
    public List<Brand> Brands { get; set; }
    public List<Product> RandomProducts { get; set; }
  }

}
