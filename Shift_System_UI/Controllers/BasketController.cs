using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [AllowAnonymous]
    public class BasketController : Controller
    {
        private const string BasketMarketSessionKey = "BasketMarket";
        private readonly ApplicationDbContext _DbContext;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly GeoLocationService _GeoLocationService;
        private readonly IOrderServiceMarket _OrderServiceMarket;

        public BasketController(ApplicationDbContext dbContext, IUnitOfWork unitOfWork, GeoLocationService geoLocationService, IOrderServiceMarket orderServiceMarket)
        {
            _DbContext = dbContext;
            _UnitOfWork = unitOfWork;
            _GeoLocationService = geoLocationService;
            _OrderServiceMarket = orderServiceMarket;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cityList = await _DbContext.Cities.ToListAsync();
            var districtList = await _DbContext.Districts.ToListAsync();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var coupons = new List<Coupon>();
            if (!string.IsNullOrEmpty(userId))
            {
                coupons = await _DbContext.Coupons.Where(a => a.AppUserId == userId).ToListAsync();
            }
            ViewBag.UserAddresses = await _DbContext.Addresses.Where(a => a.AppUserId == userId).Include(x => x.AppUser).Include(x => x.City).Include(x => x.District).Include(x => x.Neighbourhood).ToListAsync();
            ViewBag.UserCoupons = coupons;
            ViewBag.CityList = cityList;
            ViewBag.DistrictList = districtList;
            var _basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            var campaignList = await _DbContext.Campaigns.ToListAsync();
            foreach (var item in _basket)
            {
                var variant = await _DbContext.ProductVariants.Include(v => v.Product).FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);
                if (variant != null)
                {
                    var product = variant.Product;
                    var productDiscount = product.Discount ?? 0;
                    var campaignDiscount = campaignList.FirstOrDefault(c => c.SubCategoryId == product.SubCategoryId)?.DiscountRate ?? 0;
                    var totalDiscount = productDiscount + campaignDiscount;
                    var originalPrice = Convert.ToDecimal(variant.Price);
                    var discountedPrice = originalPrice * (1 - (decimal)totalDiscount / 100);
                    item.OriginalPrice = originalPrice;
                    item.DiscountedPrice = Math.Round(discountedPrice, 2);
                    item.TotalDiscountRate = totalDiscount;
                    item.Price = item.DiscountedPrice;
                }
            }
            decimal basketTotal = _basket.Sum(item => item.DiscountedPrice * item.Quantity);
            decimal basketTotalWithVAT = basketTotal * 1.20m;
            ViewBag.BasketTotal = basketTotal;
            ViewBag.BasketTotalWithVAT = basketTotalWithVAT;
            return View(_basket);
        }

        [HttpPost]
        public async Task<IActionResult> AddToBasket(Guid productVariantId)
        {
            var _findVariant = await _UnitOfWork.Repository<ProductVariant>().Entities.Include(x => x.Product).ThenInclude(x => x.ProductImages).FirstOrDefaultAsync(x => x.Id == productVariantId);
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            var existingItem = basket.FirstOrDefault(i => i.ProductVariantId == productVariantId);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                basket.Add(new BasketItem
                {
                    ImageUrl = "/uploads/productimages/" + _findVariant.Product.ProductImages.FirstOrDefault(x => x.Showcase == true).ImageUrl,
                    Color = _findVariant.Color,
                    Size = _findVariant.Size,
                    Code = _findVariant.Code,
                    ProductId = _findVariant.ProductId,
                    Slug = _findVariant?.Product?.Slug,
                    ProductVariantId = productVariantId,
                    ProductName = _findVariant.Product.Name,
                    Price = (decimal)_findVariant.Price,
                    Quantity = 1
                });
            }
            HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
            return Json(new { success = true, message = "Ürün sepete eklendi!" });
        }

        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId, int quantity, string actionType)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                if (actionType == "increase")
                {
                    item.Quantity++;
                }
                else if (actionType == "decrease")
                {
                    item.Quantity = item.Quantity > 1 ? item.Quantity - 1 : 1;
                }
                else
                {
                    item.Quantity = quantity > 0 ? quantity : 1;
                }
                HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
            }
            return RedirectToAction("Index", "Basket");
        }

        [HttpGet]
        public IActionResult RemoveFromBasket(Guid ProductVariantId)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            var item = basket.FirstOrDefault(i => i.ProductVariantId == ProductVariantId);
            basket.Remove(item);
            HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ClearBasket()
        {
            HttpContext.Session.Remove(BasketMarketSessionKey);
            return Json(new { success = true, message = Messages.BasketCleared });
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(AddOrderRequestDto request)
        {
            var result = await _OrderServiceMarket.AddOrder(request.AddressId, request.CityId, request.DistrictId, request.NeighbourhoodId, request.AddressLine1,
                request.PostalCode, request.FullName, request.Email, request.Phone);
            return Json(new { success = result.Success, message = result.Message, orderId = result.OrderId });
        }

        [HttpGet]
        public async Task<IActionResult> GetNeighbourhoodsByDistrictId(Guid districtId)
        {
            var neighbourhoods = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.DistrictId == districtId).ToListAsync();
            return Json(new { success = true, data = neighbourhoods });
        }

        [HttpGet]
        public async Task<IActionResult> GetDistrictsByCityId(Guid cityId)
        {
            var districts = await _UnitOfWork.Repository<District>().Entities.Where(d => d.CityId == cityId).ToListAsync();
            return Json(districts);
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(string orderno)
        {
            var order = await _DbContext.OrdersMarkets.Include(x => x.Neighbourhood).Include(o => o.OrderDetailMarkets).ThenInclude(od => od.Product).ThenInclude(p => p.ProductImages)
                .Include(o => o.OrderDetailMarkets).ThenInclude(od => od.Product).ThenInclude(p => p.SubCategory).Include(o => o.OrderDetailMarkets).ThenInclude(od => od.Product).ThenInclude(p => p.ProductVariants)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderno);
            if (order?.Status == true) return Forbid();
            order.Status = true;
            await _DbContext.SaveChangesAsync();
            return View(order);
        }

        [HttpGet]
        public IActionResult GetBasketItemCount()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            int itemCount = basket.Select(item => item.ProductVariantId ?? item.ProductId).Distinct().Count();
            return Json(new { success = true, count = itemCount });
        }

    }
}
