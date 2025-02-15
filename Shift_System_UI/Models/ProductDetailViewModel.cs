using static Shift_System_UI.Controllers.ProductsController;

namespace Shift_System_UI.Models
{
    public class ProductDetailViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public List<ProductVariantViewModel> Variants { get; set; } = new List<ProductVariantViewModel>();
    }
}
