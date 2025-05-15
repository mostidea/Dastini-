using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")] // Bu satır çok önemli!
  [Authorize(Roles = "Dealer,SuperAdmin")]
  public class BasketController : Controller
  {
    private const string BasketSessionKey = "Basket";
    private readonly IUnitOfWork _UnitOfWork;

    public BasketController(IUnitOfWork unitOfWork)
    {
      _UnitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult Index()
    {
      return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddToBasket(Guid productVariantId)
    {
      var _findVariant = await _UnitOfWork.Repository<ProductVariant>().Entities.Include(x => x.Product)
        .ThenInclude(x => x.ProductImages).FirstOrDefaultAsync(x => x.Id == productVariantId);
      var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey) ?? new List<BasketItem>();
      var existingItem = basket.FirstOrDefault(i => i.ProductVariantId == productVariantId);
      if (existingItem != null)
      {
        existingItem.Quantity += 1;
      }
      else
      {
        basket.Add(new BasketItem
        {
          //ImageUrl = productImage,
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
      var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
      item.Quantity = quantity;
      HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
      return Json(new { success = true, message = "Ürün miktarı güncellendi." });
    }

    [HttpPost]
    public IActionResult RemoveFromBasket(Guid productId)
    {
      var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>(BasketSessionKey);
      var item = basket.FirstOrDefault(i => i.ProductVariantId == productId);
      basket.Remove(item);
      HttpContext.Session.SetObjectAsJson(BasketSessionKey, basket);
      return Json(new { success = true, message = "Ürün sepetten kaldırıldı." });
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
