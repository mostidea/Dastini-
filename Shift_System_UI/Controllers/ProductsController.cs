using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    [AllowAnonymous]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public ProductsController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }




        public IActionResult Index()
        {
            return View();
        }







        [HttpGet]
        public async Task<IActionResult> Detail(Guid productId)
        {
            // Örnek bir ürün ID kullanılıyor (test amaçlı)
            productId = Guid.Parse("e1f15f1b-8c01-4dde-3ea1-08dd4c326237");

            var product = await _DbContext.Products
                .Where(p => p.Id == productId)
                .Select(p => new ProductDetailViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Images = _DbContext.ProductImages
                        .Where(pi => pi.ProductId == productId)
                        .Select(pi => pi.ImageUrl)
                        .ToList(),
                    Variants = _DbContext.ProductVariants
                        .Where(v => v.Status == true && v.ProductId == productId)
                        .Select(v => new ProductVariantViewModel
                        {
                            Id = v.Id,
                            Name = v.Name,
                            QRCodeImage = v.QRCodeImage,
                            BarcodeImage = v.BarcodeImage,
                            Code = v.Code,
                            Stock = v.Stock ?? 0, // Nullable int dönüşümü
                            Price = (decimal)v.Price, // float → decimal dönüşüm
                            Size = v.Size,
                            Color = v.Color
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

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
}
