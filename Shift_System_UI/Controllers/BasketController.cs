using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;
using System.Security.Claims;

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
            ViewBag.UserAddresses = await _DbContext.Addresses.Where(a => a.AppUserId == userId).Include(x => x.AppUser)
                .Include(x => x.City).Include(x => x.District).Include(x => x.Neighbourhood).ToListAsync();
            ViewBag.UserCoupons = coupons;

            ViewBag.CityList = cityList;
            ViewBag.DistrictList = districtList;

            var _basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            decimal basketTotal = _basket.Sum(item => item.Price * item.Quantity);
            decimal basketTotalWithVAT = basketTotal * 1.20m;
            ViewBag.BasketTotal = basketTotal;
            ViewBag.BasketTotalWithVAT = basketTotalWithVAT;
            return View(_basket);
        }

        [HttpPost]
        public async Task<IActionResult> AddToBasket(Guid productVariantId)
        {
            var _findVariant = await _UnitOfWork.Repository<ProductVariant>().Entities.Include(x => x.Product)
              .ThenInclude(x => x.ProductImages).FirstOrDefaultAsync(x => x.Id == productVariantId);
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
                    ProductVariantId = productVariantId,
                    ProductName = _findVariant.Product.Name,
                    Price = (decimal)_findVariant.Price,
                    Quantity = 1
                });
            }
            HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
            return Json(new { success = true, message = "Ürün sepete eklendi!" });
        }

        [HttpGet]
        public IActionResult GetBasket()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            return Json(new { success = true, data = basket });
        }

        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                item.Quantity = 1;
                HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
                return Json(new { success = true, message = "Ürün miktarı güncellendi." });
            }
            else
            {
                return Json(new { success = false, message = Messages.Product_Not_Found_TR });
            }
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
        public async Task<IActionResult> AddOrder([FromQuery] AddOrderRequest request)
        {
            var result = await _OrderServiceMarket.AddOrder(request.AddressId, request.CityId, request.DistrictId, request.NeighbourhoodId, request.AddressLine1,
                request.PostalCode, request.FullName, request.Email, request.Phone);
            return Json(new { success = result.Success, message = result.Message, orderId = result.OrderId });
        }
        public class AddOrderRequest
        {
            public Guid? AddressId { get; set; }
            public Guid? CityId { get; set; }
            public Guid? DistrictId { get; set; }
            public Guid? NeighbourhoodId { get; set; }
            public string? AddressLine1 { get; set; }
            public string? PostalCode { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
        }



        [HttpGet]
        public async Task<IActionResult> GetNeighbourhoodsByDistrictId(Guid districtId)
        {
            var neighbourhoods = await _UnitOfWork.Repository<Neighbourhood>().Entities
      .Where(n => n.DistrictId == districtId).ToListAsync();
            return Json(new { success = true, data = neighbourhoods });
        }

        [HttpGet]
        public async Task<IActionResult> GetDistrictsByCityId(Guid cityId)
        {
            var districts = await _UnitOfWork.Repository<District>().Entities
      .Where(d => d.CityId == cityId).ToListAsync();
            return Json(districts);
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(Guid orderId)
        {
            var order = await _DbContext.OrdersMarkets.Include(o => o.OrderDetailMarkets)
                    .ThenInclude(od => od.Product).ThenInclude(p => p.ProductImages).FirstOrDefaultAsync(o => o.Id == orderId);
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
