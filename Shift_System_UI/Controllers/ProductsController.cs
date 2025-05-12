using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public ProductsController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(Guid? mainCategoryId, Guid? categoryId, Guid? subCategoryId, Guid? campaignId, Guid? brandId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userFavouriteIds = new List<Guid>();
            if (!string.IsNullOrEmpty(userId))
            {
                userFavouriteIds = await _DbContext.Favourites.Where(f => f.UserId == userId).Select(f => f.ProductVariantId).ToListAsync();
            }
            ViewBag.UserFavourites = userFavouriteIds;

            var campaigns = await _DbContext.Campaigns.AsNoTracking().ToListAsync();
            ViewBag.Campaigns = campaigns;

            ViewBag.CatList = await _DbContext.SubCategories.Where(x => x.Status == true).ToListAsync();
            ViewBag.BrandList = await _DbContext.Brands.Where(x => x.Status == true).ToListAsync();
            ViewBag.SelectedMainCategoryId = mainCategoryId;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedSubCategoryId = subCategoryId;
            ViewBag.SelectedCampaignId = campaignId;
            var query = _DbContext.Products.Include(p => p.ProductImages).Include(p => p.ProductVariants).AsQueryable();

            if (brandId.HasValue && brandId != Guid.Empty)
            {
                ViewBag.SelectedBrandId = brandId;
                query = query.Where(p => p.BrandId == brandId.Value);
            }

            Guid? campaignSubCategoryId = null;
            if (campaignId.HasValue && campaignId != Guid.Empty)
            {
                var campaign = await _DbContext.Campaigns.Include(c => c.SubCategory).FirstOrDefaultAsync(c => c.Id == campaignId.Value);
                if (campaign?.SubCategoryId != null)
                {
                    campaignSubCategoryId = campaign.SubCategoryId;
                    query = query.Where(p => p.SubCategoryId == campaign.SubCategoryId);
                }
            }
            if (subCategoryId.HasValue && subCategoryId != Guid.Empty)
            {
                query = query.Where(p => p.SubCategoryId == subCategoryId.Value);
            }
            else if (categoryId.HasValue && categoryId != Guid.Empty)
            {
                var subCategoryIds = await _DbContext.SubCategories.Where(sc => sc.CategoryId == categoryId.Value).Select(sc => sc.Id).ToListAsync();
                query = query.Where(p => subCategoryIds.Contains(p.SubCategoryId));
            }
            else if (mainCategoryId.HasValue && mainCategoryId != Guid.Empty)
            {
                var categoryIds = await _DbContext.Categories.Where(c => c.MainCategoryId == mainCategoryId.Value).Select(c => c.Id).ToListAsync();
                var subCategoryIds = await _DbContext.SubCategories.Where(sc => categoryIds.Contains(sc.CategoryId)).Select(sc => sc.Id).ToListAsync();
                query = query.Where(p => subCategoryIds.Contains(p.SubCategoryId));
            }
            var products = await query.OrderByDescending(x => x.CreatedDate).Take(50).ToListAsync();
            return View(products);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> FilterProducts(string[] sizes, string[] colors, Guid[] categoryIds, Guid[] brandIds, Guid? campaignId, int skip = 0, int take = 20)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userFavouriteIds = new List<Guid>();
            if (!string.IsNullOrEmpty(userId))
            {
                userFavouriteIds = await _DbContext.Favourites.Where(f => f.UserId == userId).Select(f => f.ProductVariantId).ToListAsync();
            }
            ViewBag.UserFavourites = userFavouriteIds;

            var campaigns = await _DbContext.Campaigns.AsNoTracking().ToListAsync();
            ViewBag.Campaigns = campaigns;

            var query = _DbContext.Products.Include(p => p.Brand).Include(p => p.SubCategory).Include(p => p.ProductImages).Include(p => p.ProductVariants).AsQueryable();
            if (campaignId.HasValue && campaignId != Guid.Empty)
            {
                var campaign = await _DbContext.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == campaignId.Value);
                if (campaign?.SubCategoryId != null)
                {
                    query = query.Where(p => p.SubCategoryId == campaign.SubCategoryId);
                }
            }
            if (sizes != null && sizes.Any())
            {
                query = query.Where(p => p.ProductVariants.Any(v => sizes.Contains(v.Size)));
            }
            if (colors != null && colors.Any())
            {
                query = query.Where(p => p.ProductVariants.Any(v => colors.Contains(v.Color)));
            }
            if (brandIds != null && brandIds.Any())
            {
                query = query.Where(p => brandIds.Contains(p.BrandId));
            }

            if (categoryIds != null && categoryIds.Any())
            {
                query = query.Where(p => categoryIds.Contains(p.SubCategoryId));
            }
            var filteredProducts = await query.OrderByDescending(p => p.CreatedDate).Skip(skip).Take(take).ToListAsync();
            return PartialView("_ProductListPartial", filteredProducts);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> SearchProducts(string searchTerm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userFavouriteIds = new List<Guid>();
            if (!string.IsNullOrEmpty(userId))
            {
                userFavouriteIds = await _DbContext.Favourites.Where(f => f.UserId == userId).Select(f => f.ProductVariantId).ToListAsync();
            }
            ViewBag.UserFavourites = userFavouriteIds;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CatList = await _DbContext.SubCategories.Where(x => x.Status == true).ToListAsync();
            ViewBag.BrandList = await _DbContext.Brands.Where(x => x.Status == true).ToListAsync();
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction("Index");
            }
            var products = await _DbContext.Products.Include(x => x.Brand).Include(x => x.SubCategory).Include(x => x.ProductImages)
              .Include(x => x.ProductVariants).Where(p => p.Name.Contains(searchTerm) || p.ProductVariants.Any(v => v.Code.Contains(searchTerm))).ToListAsync();
            return View("Index", products);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return Json(new { success = false, data = new List<object>() });
            }
            var products = await _DbContext.Products.Include(x => x.ProductImages).Where(p => p.Name.Contains(searchTerm) || p.ProductVariants.Any(v => v.Code.Contains(searchTerm)))
      .Take(5).Select(p => new
      {
          Slug = p.Slug,
          Name = p.Name,
          ImageUrl = p.ProductImages.FirstOrDefault().ImageUrl ?? "default.jpg",
          Price = (decimal?)p.ProductVariants.OrderBy(v => v.Price).FirstOrDefault().Price ?? 0m
      }).ToListAsync();
            return Json(new { success = true, data = products });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Detail(string id)
        {
            var product = _DbContext.Products.Where(p => p.Slug == id).Select(p => new ProductDetailViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Images = _DbContext.ProductImages.Where(pi => pi.ProductId == p.Id).Select(pi => pi.ImageUrl).ToList(),
                Variants = _DbContext.ProductVariants.Where(v => v.Status == true && v.ProductId == p.Id).Select(v => new ProductVariantViewModel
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
                }).ToList()
            }).FirstOrDefault();
            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Favourites()
        {
            var campaignGroups = await _DbContext.Campaigns.Include(c => c.SubCategory).ThenInclude(sc => sc.Category).GroupBy(c => new { c.Name, c.ImageUrl, c.DiscountRate }).Select(g => new CampaignGroupedViewModel { Id = g.First().Id, Name = g.Key.Name, ImageUrl = g.Key.ImageUrl, DiscountRate = g.Key.DiscountRate, SubCategoryNames = g.Select(x => x.SubCategory.Name).Distinct().ToList() }).ToListAsync();
            var campaigns = await _DbContext.Campaigns.ToListAsync();
            ViewBag.Campaigns = campaigns;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favourites = await _DbContext.Favourites.Where(x => x.UserId == userId).Include(x => x.ProductVariant).ThenInclude(pv => pv.Product)
                  .ThenInclude(p => p.ProductImages).Include(x => x.ProductVariant).ThenInclude(pv => pv.Product).ThenInclude(p => p.SubCategory).ToListAsync();
            return View(favourites);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddFavourite(Guid ProductVariantId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Json(new { success = false, message = "Lütfen giriş yapınız!" });
            }

            var existing = await _DbContext.Favourites
                .FirstOrDefaultAsync(f => f.ProductVariantId == ProductVariantId && f.UserId == userId);

            if (existing != null)
            {
                _DbContext.Favourites.Remove(existing);
                await _DbContext.SaveChangesAsync();
                return Json(new { success = true, message = "Favorilerden kaldırıldı", isFavourite = false });
            }

            await _DbContext.Favourites.AddAsync(new Favourite
            {
                ProductVariantId = ProductVariantId,
                UserId = userId
            });

            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = "Ürün favorilere eklendi", isFavourite = true });
        }

        [HttpGet]
        public async Task<IActionResult> DeleteFavourite(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favourite = await _DbContext.Favourites.FindAsync(id);
            if (favourite != null && favourite.UserId == userId)
            {
                _DbContext.Favourites.Remove(favourite);
                await _DbContext.SaveChangesAsync();
            }
            return Redirect("/Products/Favourites/");
        }

    }
}
