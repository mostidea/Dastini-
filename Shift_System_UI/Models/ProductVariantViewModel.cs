namespace Shift_System_UI.Models
{
    public class ProductVariantViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string QRCodeImage { get; set; }
        public string BarcodeImage { get; set; }
        public string Code { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
    }
}
