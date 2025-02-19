using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public BasketController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var citylist = await _DbContext.Cities.ToListAsync();
            var districtlist = await _DbContext.Districts.ToListAsync();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = new List<Address>();
            if (!string.IsNullOrEmpty(userId))
            {
                addresses = await _DbContext.Addresses
                    .Where(a => a.AppUserId == userId)
                    .ToListAsync();
            }
            ViewBag.UserAddresses = addresses;
            return View();
        }

        [HttpPost]
        public IActionResult AddToBasket(Guid productId, Guid productVariantId, string size, string color, string productName, string productCode, decimal price, int quantity = 1)
        {
            // Vitrin görselini bul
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
                return Json(new { success = false, message = "Sepetiniz boş." });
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
                return Json(new { success = false, message = "Ürün bulunamadı." });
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
            return Json(new { success = true, message = "Sepet temizlendi." });
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(Guid addressId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Giriş yapmalısınız!" });
            }
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            if (basket == null || !basket.Any())
            {
                return Json(new { success = false, message = "Sepetiniz boş!" });
            }
            var totalPrice = basket.Sum(item => item.Price * item.Quantity);
            string orderNumber;
            do
            {
                var todayDate = DateTime.Now.ToString("yyyyMMdd");
                var randomCounter = new Random().Next(1, 9999); // 10 ile 99 arasında rastgele bir sayı
                orderNumber = $"SP{todayDate}-{randomCounter}";
            } while (await _DbContext.OrdersMarkets.AnyAsync(o => o.OrderNumber == orderNumber));
            var order = new OrderMarket
            {
                OrderNumber = orderNumber,
                AppUserId = userId,
                AddressId = addressId,
                TotalPrice = totalPrice,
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
            return Json(new { success = true, message = "Sipariş oluşturuldu!" });
        }
    }
}
