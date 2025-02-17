using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;
using Shift_System_UI.Models;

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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.CatList = await _DbContext.SubCategories.Where(x => x.Status == true).ToListAsync();
            ViewBag.BrandList = await _DbContext.Brands.Where(x => x.Status == true).ToListAsync();
                        var _result = await _DbContext.Products
                .Include(x => x.ProductImages)
                .Include(x => x.ProductVariants) 
                .ToListAsync();
                        return View(_result);
        }


        [HttpGet]
        public async Task<IActionResult> Detail(Guid productId)
        {
            var product = await _DbContext.Products.Where(p => p.Id == productId).Select(p => new ProductDetailViewModel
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
                   Stock = v.Stock ?? 0,
                   Price = (decimal)v.Price,
                   Size = v.Size,
                   Color = v.Color
               })
               .ToList()
            }).FirstOrDefaultAsync();
            return View(product);
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Favourites()
        {
            var _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Favourites.Where(x => x.UserId == _UserId).Include(x => x.ProductVariant).ThenInclude(x => x.Product).ThenInclude(x => x.ProductImages).ToListAsync();
            return View(_result);
        }



        //[HttpPost]
        //public IActionResult AddFavourite(AddFavouriteProductModel model)
        //{
        //    model.UserId
        //    var _dto = new Favourite()
        //    {
        //        pro
        //    };

        //    return Json(true);
        //}

        //public class AddFavouriteProductModel
        //{
        //    public Guid ProductVariantId { get; set; }
        //    public Guid UserId { get; set; }
        //}


    }
}

