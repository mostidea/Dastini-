namespace Shift_System.Domain.Entities.Models
{
  public class OrderListDto
  {
    public Guid Id { get; set; }
    public string OrderNumber { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime? CreatedDate { get; set; }
    public bool? IsPaid { get; set; }
    public string StoreName { get; set; }
    public string OperationTypeName { get; set; }
  }
  public class OrderMarketListDto
  {
    public Guid Id { get; set; }
    public int? CargoCompany { get; set; }
    public string OrderNumber { get; set; }
    public string StoreName { get; set; }
    public decimal TotalPrice { get; set; }
    public string OperationTypeName { get; set; }
    public bool? Shipped { get; set; }
    public DateTime? CreatedDate { get; set; }
  }
}
