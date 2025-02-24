using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public BasketController(ApplicationDbContext dbContext, IUnitOfWork unitOfWork)
        {
            _DbContext = dbContext;
            _UnitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cityList = await _DbContext.Cities.ToListAsync();
            var districtList = await _DbContext.Districts.ToListAsync();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = new List<Address>();
            if (!string.IsNullOrEmpty(userId))
            {
                addresses = await _DbContext.Addresses.Where(a => a.AppUserId == userId).ToListAsync();
            }
            ViewBag.UserAddresses = addresses;
            ViewBag.CityList = cityList;
            ViewBag.DistrictList = districtList;
            return View();
        }

        [HttpPost]
        public IActionResult AddToBasket(Guid productId, Guid productVariantId, string size, string color, string productName, string productCode, decimal price, int quantity = 1)
        {
            var productImage = _DbContext.ProductImages
                    .Where(pi => pi.ProductId == productId && pi.Showcase == true)
                    .Select(pi => pi.ImageUrl)
                    .FirstOrDefault();
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey) ?? new List<BasketItem>();
            var existingItem = basket.FirstOrDefault(i => i.ProductVariantId == productVariantId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                basket.Add(new BasketItem
                {
                    ImageUrl = ("/uploads/productimages/" + productImage) ?? "~/uploads/productimages/default.jpg",
                    Color = color,
                    Size = size,
                    Code = productCode,
                    ProductId = productId,
                    ProductVariantId = productVariantId,
                    ProductName = productName,
                    Price = price,
                    Quantity = quantity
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
        public IActionResult UpdateQuantity(Guid productId, int quantity)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            if (basket == null)
            {
                return Json(new { success = false, message = Messages.BasketNull });
            }
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
                return Json(new { success = true, message = "Ürün miktarı güncellendi." });
            }
            else
            {
                return Json(new { success = false, message = Messages.Product_Not_Found_TR });
            }
        }

        [HttpPost]
        public IActionResult RemoveFromBasket(Guid productId)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            if (basket == null)
            {
                return Json(new { success = false, message = "Sepetiniz boş." });
            }
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                basket.Remove(item);
                HttpContext.Session.SetObjectAsJson(BasketMarketSessionKey, basket);
                return Json(new { success = true, message = "Ürün sepetten kaldırıldı." });
            }
            else
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }
        }

        [HttpPost]
        public IActionResult ClearBasket()
        {
            HttpContext.Session.Remove(BasketMarketSessionKey);
            return Json(new { success = true, message = Messages.BasketCleared });
        }







        [HttpPost]
        public async Task<IActionResult> AddOrder(Guid? addressId, Guid? cityId, Guid? districtId, string? addressLine1, string? addressLine2, string? postalCode)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isUserLoggedIn = !string.IsNullOrEmpty(userId);

            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            if (basket == null || !basket.Any())
            {
                return Json(new { success = false, message = Messages.BasketNull });
            }

            if (isUserLoggedIn && addressId == null)
            {
                return Json(new { success = false, message = "Lütfen bir adres seçiniz!" });
            }

            if (!isUserLoggedIn && (cityId == null || districtId == null || string.IsNullOrEmpty(addressLine1) || string.IsNullOrEmpty(postalCode)))
            {
                return Json(new { success = false, message = "Lütfen tüm adres bilgilerini doldurunuz!" });
            }

            Guid? selectedCityId = isUserLoggedIn ? await _DbContext.Addresses.Where(a => a.Id == addressId).Select(a => a.CityId).FirstOrDefaultAsync()
                : cityId;

            if (selectedCityId == null)
            {
                return Json(new { success = false, message = "Şehir bilgisi bulunamadı!" });
            }

            var selectedCity = await _DbContext.Cities.FirstOrDefaultAsync(c => c.Id == selectedCityId);
            if (selectedCity == null || string.IsNullOrEmpty(selectedCity.Lat) || string.IsNullOrEmpty(selectedCity.Long))
            {
                return Json(new { success = false, message = "Sipariş verilen şehrin konum bilgisi eksik!" });
            }

            if (!double.TryParse(selectedCity.Lat, out double cityLat) || !double.TryParse(selectedCity.Long, out double cityLong))
            {
                return Json(new { success = false, message = "Sipariş verilen şehrin koordinatları geçersiz!" });
            }

            var selectedStore = await _DbContext.Stores
                .Where(s => s.CityId == selectedCityId)
                .OrderBy(s => s.CreatedDate)
                .FirstOrDefaultAsync();

            if (selectedStore == null)
            {
                var allCities = await _DbContext.Cities
                    .Where(c => !string.IsNullOrEmpty(c.Lat) && !string.IsNullOrEmpty(c.Long) && c.Id != selectedCityId)
                    .ToListAsync();

                var nearestCity = allCities
                    .Select(c => new
                    {
                        City = c,
                        Distance = GetDistance(cityLat, cityLong, double.Parse(c.Lat), double.Parse(c.Long))
                    })
                    .OrderBy(c => c.Distance)
                    .FirstOrDefault()?.City;

                if (nearestCity != null)
                {
                    selectedStore = await _DbContext.Stores
                        .Where(s => s.CityId == nearestCity.Id)
                        .OrderBy(s => s.CreatedDate)
                        .FirstOrDefaultAsync();
                }
            }

            selectedStore ??= await _DbContext.Stores.OrderBy(s => s.CreatedDate).FirstOrDefaultAsync();

            if (selectedStore == null)
            {
                return Json(new { success = false, message = "Sistemde hiçbir mağaza bulunamadı!" });
            }

            string orderNumber;
            do
            {
                var todayDate = DateTime.Now.ToString("yyyyMMdd");
                var randomCounter = new Random().Next(1, 9999);
                orderNumber = $"SP{todayDate}-{randomCounter}";
            } while (await _DbContext.OrdersMarkets.AnyAsync(o => o.OrderNumber == orderNumber));

            var order = new OrderMarket
            {
                OrderNumber = orderNumber,
                AppUserId = isUserLoggedIn ? userId : null,
                AddressId = isUserLoggedIn ? addressId : null,
                CityId = isUserLoggedIn ? null : cityId,
                DistrictId = isUserLoggedIn ? null : districtId,
                AddressLine1 = isUserLoggedIn ? null : addressLine1,
                AddressLine2 = isUserLoggedIn ? null : addressLine2,
                PostalCode = isUserLoggedIn ? null : postalCode,
                TotalPrice = basket.Sum(item => item.Price * item.Quantity),
                StoreId = selectedStore.Id,
                CreatedDate = DateTime.Now
            };

            _DbContext.OrdersMarkets.Add(order);
            await _DbContext.SaveChangesAsync();

            foreach (var item in basket)
            {
                var orderDetail = new OrderDetailMarket
                {
                    OrderMarketId = order.Id,
                    ProductId = item.ProductId,
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                _DbContext.OrderDetailMarkets.Add(orderDetail);
            }

            await _DbContext.SaveChangesAsync();
            HttpContext.Session.Remove(BasketMarketSessionKey);

            return Json(new { success = true, orderId = order.Id, message = Messages.OrderCreated });
        }
        private static double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Dünya yarıçapı (km)
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; // Kilometre cinsinden mesafe
        }
        private static double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }









        [HttpGet]
        public async Task<IActionResult> GetDistrictsByCityId(Guid cityId)
        {
            if (cityId == Guid.Empty)
                return Json(new { success = false, message = "Şehir ID geçersiz!" });

            var districts = await _UnitOfWork.Repository<District>().Entities
                .Where(d => d.CityId == cityId)
                .ToListAsync();

            return Json(districts);
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(Guid orderId)
        {
            var order = await _DbContext.OrdersMarkets.Include(o => o.OrderDetailMarkets)
                    .ThenInclude(od => od.Product).ThenInclude(p => p.ProductImages).FirstOrDefaultAsync(o => o.Id == orderId);
            return View(order);
        }

    }
}
