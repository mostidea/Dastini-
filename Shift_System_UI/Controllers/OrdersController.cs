using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;
using System.Security.Claims;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public OrdersController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Guid? addressId, string city, string district, string addressLine, string postalCode)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("BasketMarket");
            if (basket == null || !basket.Any())
            {
                return Json(new { success = false, message = "Sepetiniz boş." });
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Address address;

            if (userId != null)
            {
                // Kullanıcı giriş yapmışsa, adresi seçilen addressId ile al
                address = await _DbContext.Addresses.FindAsync(addressId);
                if (address == null)
                {
                    return Json(new { success = false, message = "Adres bulunamadı." });
                }
            }
            else
            {
                // Kullanıcı giriş yapmamışsa, yeni adres oluştur
                address = new Address
                {
                    City = city.,
                    District = district,
                    AddressLine1 = addressLine,
                    PostalCode = postalCode
                };
                _DbContext.Addresses.Add(address);
                await _DbContext.SaveChangesAsync();
            }

            var order = new OrderMarket
            {
                TotalPrice = basket.Sum(item => item.Price * item.Quantity),
                AppUserId = userId,
                AddressId = address.Id,
                OrderNumber = Guid.NewGuid().ToString(),
                TrackingNumber = Guid.NewGuid().ToString()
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
            HttpContext.Session.Remove("BasketMarket");

            return Json(new { success = true, message = "Siparişiniz başarıyla oluşturuldu." });
        }
    }
}