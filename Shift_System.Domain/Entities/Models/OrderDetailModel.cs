namespace Shift_System.Domain.Entities.Models
{
    public class OrderDetailModel
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? OperationTypeName { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
