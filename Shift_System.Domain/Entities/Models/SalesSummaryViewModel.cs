using System.Globalization;

namespace Shift_System.Domain.Entities.Models
{
  public class SalesSummaryViewModel
  {
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProductCount { get; set; }
    public decimal TotalRevenue { get; set; }

    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy", new CultureInfo("tr-TR"));

    public decimal RefundAmount { get; set; }
    public decimal CompletedAmount { get; set; }
    public decimal Profit { get; set; }

  }
}
