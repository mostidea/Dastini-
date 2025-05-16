using System.Globalization;

namespace Shift_System.Domain.Entities.Models
{
  public class SalesSummaryViewModel
  {
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy", new CultureInfo("tr-TR"));

    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalProductCount { get; set; }

    public decimal RefundAmount { get; set; }
    public decimal CompletedAmount { get; set; }
    public decimal Profit { get; set; }


    public int CompletedOrderCount { get; set; }
    public int RefundedOrderCount { get; set; }
    public int OtherOrderCount { get; set; }

  }
}
