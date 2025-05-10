namespace Shift_System.Domain.Entities.Models
{
    public class BasketItem
    {
        public string Slug { get; set; }
        public Guid ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? ProductName { get; set; }
        public string? Color { get; set; }
        public string? Size { get; set; }
        public string? Code { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int TotalDiscountRate { get; set; }
        public decimal DiscountAmount => OriginalPrice - DiscountedPrice;
    }
}