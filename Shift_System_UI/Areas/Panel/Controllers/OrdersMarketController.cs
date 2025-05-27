using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using Shift_System_UI.Data;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,Dealer")]
  public class OrdersMarketController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IOrderServiceMarket _OrderServiceMarket;
    private readonly ICargoService _CargoService;
    private readonly IHttpClientFactory _httpClientFactory;

    public OrdersMarketController(IUnitOfWork unitOfWork, IOrderServiceMarket orderServiceMarket, ICargoService cargoService, IHttpClientFactory httpClientFactory)
    {
      _UnitOfWork = unitOfWork;
      _OrderServiceMarket = orderServiceMarket;
      _CargoService = cargoService;
      _httpClientFactory = httpClientFactory;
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

    private async Task<bool> IsOrderAccessibleByUser(Guid orderId)
    {
      if (User.IsInRole("SuperAdmin"))
        return true;

      var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
      var store = await _UnitOfWork.Repository<Store>().Entities.FirstOrDefaultAsync(s => s.UserId == userId);

      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId && x.StoreId == store.Id);

      return order != null;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMNGBarcode([FromBody] Guid orderId)
    {
      if (!await IsOrderAccessibleByUser(orderId))
        return Forbid();

      var result = await _CargoService.CreateMNGOrderAsync(orderId);
      if (result == null)
      {
        return Ok(new { success = false, message = "Sipariş oluşturulamadı veya zaten kargoya verildi." });
      }

      var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderId);
      if (order != null)
      {
        order.Shipped = true;
        order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderPrepearingOperationTypeId);
        order.CargoCompany = 1;
        order.MNGReferenceId = result.referenceId;
        order.MNGOrderInvoiceId = result.orderInvoiceId;
        order.MNGShipperBranchCode = result.shipperBranchCode;
        await _UnitOfWork.Save(new CancellationToken());
      }

      return Ok(new
      {
        success = true,
        referenceId = result.referenceId,
        invoiceId = result.orderInvoiceId,
        branch = result.shipperBranchCode
      });
    }

    [HttpGet]
    public async Task<IActionResult> GetMNGBarcodes(Guid orderId)
    {
      if (!await IsOrderAccessibleByUser(orderId))
        return Forbid();

      var result = await _CargoService.CreateMNGBarcodeZplAsync(orderId);
      if (result == null || !result.Any())
        return BadRequest("Etiket alınamadı");

      return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> TrackMNGShipment(string referenceId)
    {
      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.MNGReferenceId == referenceId);

      if (order == null || !await IsOrderAccessibleByUser(order.Id))
        return Forbid();

      var token = await _CargoService.GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<MngTokenResponse>(token);

      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return BadRequest("Token alınamadı");

      var client = _httpClientFactory.CreateClient();
      var url = $"https://testapi.mngkargo.com.tr/mngapi/api/standardqueryapi/trackshipment/{referenceId}";

      var request = new HttpRequestMessage(HttpMethod.Get, url);
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.jwt);
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

      var response = await client.SendAsync(request);
      var json = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
        return BadRequest("Takip isteği başarısız: " + json);

      return Content(json, "application/json");
    }

    [HttpPost]
    public async Task<IActionResult> CancelMNGShipment([FromBody] Guid orderId)
    {
      if (!await IsOrderAccessibleByUser(orderId))
        return Forbid();

      var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderId);
      if (order == null || string.IsNullOrEmpty(order.MNGReferenceId))
        return BadRequest("Geçerli bir sipariş bulunamadı.");

      var result = await _CargoService.CancelMNGOrderAsync(order.MNGReferenceId);
      if (!result)
        return BadRequest("İptal işlemi başarısız oldu.");

      order.Shipped = false;
      order.MNGBarcoded = false;
      order.MNGReferenceId = null;
      order.MNGZplContentJson = null;
      order.MNGOrderInvoiceId = null;
      order.MNGShipperBranchCode = null;
      await _UnitOfWork.Save(new CancellationToken());
      return Ok(new { success = true, message = "Kargo gönderimi başarıyla iptal edildi." });
    }

  }
}
