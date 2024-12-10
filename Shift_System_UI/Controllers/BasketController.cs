using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Addresses.Queries;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [AllowAnonymous]
    public class BasketController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMediator _Mediator;

        public BasketController(UserManager<AppUser> userManager, IMediator mediator)
        {
            _userManager = userManager;
            _Mediator = mediator;
        }

        private const string BasketSessionKey = "Basket";


        [HttpGet]
        public IActionResult Index()
        {
            var user = _userManager.GetUserAsync(User).Result;
            if (user == null || string.IsNullOrEmpty(user.Id))
            {
                return View(null);
            }
            var _userid = user.Id;
            GetUserAddressesQuery getUserAddressesQuery = new();
            getUserAddressesQuery.UserId = Guid.Parse(_userid);
            var getaddress = _Mediator.Send(getUserAddressesQuery);
            return View(getaddress.Result.Data);
        }

        // Sepete ürün ekleme
        [HttpPost]
        public IActionResult AddToBasket(Guid productId, string productName, decimal price, int quantity = 1, string productimage = null)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();

            var existingItem = basket.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                // Ürün zaten varsa, miktarı güncelle
                existingItem.Quantity += quantity;
            }
            else
            {
                // Yeni bir ürün ekle
                basket.Add(new BasketItem
                {
                    ImageUrl = productimage,
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = quantity
                });
            }

            HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
            return Json(new { success = true, message = "Ürün sepete eklendi!" });
        }

        // Sepetteki ürünleri listeleme
        [HttpGet]
        public IActionResult GetBasket()
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();
            return Json(new { success = true, data = basket });
        }

        // Sepetteki ürün miktarını güncelleme
        [HttpPost]
        public IActionResult UpdateQuantity(Guid productId, int quantity)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey);
            if (basket == null)
                return Json(new { success = false, message = "Sepetiniz boş." });

            var item = basket.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
                return Json(new { success = true, message = "Ürün miktarı güncellendi." });
            }

            return Json(new { success = false, message = "Ürün bulunamadı." });
        }

        // Sepetten ürün silme
        [HttpPost]
        public IActionResult RemoveFromBasket(Guid productId)
        {
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey);
            if (basket == null)
                return Json(new { success = false, message = "Sepetiniz boş." });

            var item = basket.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                basket.Remove(item);
                HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
                return Json(new { success = true, message = "Ürün sepetten kaldırıldı." });
            }

            return Json(new { success = false, message = "Ürün bulunamadı." });
        }

        // Sepeti tamamen boşaltma
        [HttpPost]
        public IActionResult ClearBasket()
        {
            HttpContext.Session.Remove(BasketSessionKey);
            return Json(new { success = true, message = "Sepet temizlendi." });
        }
    }
}
