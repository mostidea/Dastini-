using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    [Authorize(Roles = "Dealer")]
    public class BasketController : Controller
    {
        private const string BasketSessionKey = "Basket";

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddToBasket(Guid productId, Guid productVariantId, string size, string color, string productName, string productCode, decimal price, int quantity = 1, string productImage = null)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();
            var existingItem = basket.FirstOrDefault(i => i.ProductVariantId == productVariantId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                basket.Add(new BasketItem
                {
                    ImageUrl = productImage,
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
            HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
            return Json(new { success = true, message = "Ürün sepete eklendi!" });
        }

        [HttpGet]
        public IActionResult GetBasket()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();
            return Json(new { success = true, data = basket });
        }

        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId, int quantity)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey);
            if (basket == null)
            {
                return Json(new { success = false, message = "Sepetiniz boş." });
            }
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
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
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey);
            if (basket == null)
            {
                return Json(new { success = false, message = "Sepetiniz boş." });
            }
            var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
            if (item != null)
            {
                basket.Remove(item);
                HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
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
            HttpContext.Session.Remove(BasketSessionKey);
            return Json(new { success = true, message = "Sepet temizlendi." });
        }

        [HttpGet]
        public IActionResult GetBasketItemCount()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();
            int itemCount = basket.Select(item => item.ProductVariantId ?? item.ProductId).Distinct().Count();
            return Json(new { success = true, count = itemCount });
        }

    }
}
