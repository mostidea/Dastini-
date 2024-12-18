namespace Shift_System.Domain.Entities.Models
{
    public class WarehouseSalesReportViewModel
    {
        public string? WarehouseName { get; set; }    // Depo Adı
        public string? ProductName { get; set; }      // Ürün Adı
        public DateTime SaleDate { get; set; }       // Satış Tarihi
        public int TotalSold { get; set; }           // Toplam Satış Adedi
        public decimal TotalSalesAmount { get; set; } // Toplam Satış Tutarı
        public string? ImageUrl { get; set; }         // Ürün Görsel URL
    }
}
