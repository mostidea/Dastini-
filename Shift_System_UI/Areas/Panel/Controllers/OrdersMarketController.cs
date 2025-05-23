using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System_UI.Data;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,Dealer")]
  public class OrdersMarketController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IOrderServiceMarket _OrderServiceMarket;
    private readonly ICargoService _cargoService;

    public OrdersMarketController(IUnitOfWork unitOfWork, IOrderServiceMarket orderServiceMarket, ICargoService cargoService)
    {
      _UnitOfWork = unitOfWork;
      _OrderServiceMarket = orderServiceMarket;
      _cargoService = cargoService;
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
      var orderDetails = await _OrderServiceMarket.GetOrderDetailsByIdAsync(id);
      var orderMarket = orderDetails.First().OrderMarket;
      if (!User.IsInRole("SuperAdmin"))
      {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var isOwner = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(x => x.Id == orderMarket.StoreId && x.UserId == currentUserId);
        if (!isOwner)
          return Forbid();
      }
      ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).Include(x => x.City).Include(x => x.District).ToListAsync();
      var storeStockList = orderMarket.StoreId.HasValue
          ? await _UnitOfWork.Repository<ProductStockOfStore>().Entities.Where(x => x.StoreId == orderMarket.StoreId).ToListAsync()
          : new List<ProductStockOfStore>();
      var productVariantStockList = User.IsInRole("SuperAdmin")
          ? await _UnitOfWork.Repository<ProductVariant>().Entities.Where(x => orderDetails.Select(d => d.ProductVariantId).Distinct().Contains(x.Id)).ToListAsync()
          : new List<ProductVariant>();
      ViewBag.StoreStockList = storeStockList;
      ViewBag.MainStockList = User.IsInRole("SuperAdmin") ? productVariantStockList : null;
      return View(orderDetails);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> AssignStoreToOrderMarket([FromBody] AssignStoreModel model)
    {
      var orderMarket = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == model.OrderMarketId);
      orderMarket.StoreId = model.StoreId;
      await _UnitOfWork.Save(new CancellationToken());
      return Ok(new { success = true, message = "Sipariş mağazaya başarıyla atandı." });
    }

    [HttpPost]
    public async Task<IActionResult> CreateShipment([FromForm] Guid orderId, [FromForm] int cargoCompany)
    {
      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId);
      if (!User.IsInRole("SuperAdmin"))
      {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var isOwner = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(x => x.Id == order.StoreId && x.UserId == currentUserId);
        if (!isOwner)
          return Forbid();
      }
      var result = cargoCompany switch
      {
        1 => await _cargoService.CreateMNGShipmentAsync(orderId),
        2 => await _cargoService.CreateYurticiShipmentAsync(orderId),
        _ => (false, "Desteklenmeyen kargo firması", null)
      };
      if (!result.Success)
      {
        return BadRequest(result.Message + (result.Result?.ToString()?.StartsWith("<") == true ? " (HTML cevap geldi)" : ""));
      }
      return Ok(new { result.Message, result.Result });
    }

    [HttpPost]
    public async Task<IActionResult> GetZplContent(Guid orderId)
    {
      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId);
      if (!User.IsInRole("SuperAdmin"))
      {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var isOwner = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(x => x.Id == order.StoreId && x.UserId == currentUserId);
        if (!isOwner)
          return Forbid();
      }
      var result = await _cargoService.GetYurticiZplAsync(orderId);
      return result.Success ? Ok(new { zpl = result.Zpl }) : BadRequest("ZPL çıktısı alınamadı.");
    }

    [HttpPost]
    public async Task<IActionResult> QueryShipment(string cargoKey)
    {
      var result = await _cargoService.QueryShipmentAsync(cargoKey);
      return Ok(result);
    }

    private IActionResult HandleResult((bool Success, string Message, object Result) result)
    {
      return result.Success ? Ok(new { result.Message, result.Result }) : BadRequest(result.Message);
    }

  }
}
