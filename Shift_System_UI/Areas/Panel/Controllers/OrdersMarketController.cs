using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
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
            ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).ToListAsync();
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
            if (model == null || model.OrderMarketId == Guid.Empty || model.StoreId == Guid.Empty)
            {
                return BadRequest("Geçersiz veri.");
            }
            var orderMarket = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == model.OrderMarketId);
            orderMarket.StoreId = model.StoreId;
            await _UnitOfWork.Save(new CancellationToken());
            return Ok(new { success = true, message = "Sipariş mağazaya başarıyla atandı." });
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipment(Guid orderId, int cargoCompany)
        {
            var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId);
            if (order == null)
                return NotFound("Sipariş bulunamadı");
            if (!User.IsInRole("SuperAdmin"))
            {
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var isOwner = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(x => x.Id == order.StoreId && x.UserId == currentUserId);
                if (!isOwner)
                    return Forbid(); // 403
            }
            return cargoCompany switch
            {
                1 => HandleResult(await _cargoService.CreateMNGShipmentAsync(orderId)),
                2 => HandleResult(await _cargoService.CreateYurticiShipmentAsync(orderId)),
                _ => BadRequest("Desteklenmeyen kargo firması")
            };
        }

        [HttpPost]
        public async Task<IActionResult> GetZplContent(Guid orderId)
        {
            var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId);
            if (order == null)
                return NotFound("Sipariş bulunamadı");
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

        [HttpPost]
        public async Task<IActionResult> CreateShipmentZincirli()
        {
            // 1. Adım: Token Al
            using var httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Add("x-ibm-client-id", "SENIN_CLIENT_ID");
            httpClient.DefaultRequestHeaders.Add("x-ibm-client-secret", "SENIN_SECRET_KEY");

            var tokenRequest = new
            {
                customerNumber = "3095135131",
                password = "123Mng.123",
                identityType = 1
            };

            var tokenContent = new StringContent(JsonSerializer.Serialize(tokenRequest), Encoding.UTF8, "application/json");
            var tokenResponse = await httpClient.PostAsync("https://api.mngkargo.com.tr/mngapi/api/token", tokenContent);
            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

            var tokenData = JsonSerializer.Deserialize<MngTokenResponse>(tokenJson);
            var token = tokenData?.data?.token;

            if (string.IsNullOrEmpty(token))
                return Json(new { success = false, message = "Token alınamadı!" });

            // 2. Adım: Gönderi Oluştur
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpClient.DefaultRequestHeaders.Add("x-ibm-client-id", "SENIN_CLIENT_ID");
            httpClient.DefaultRequestHeaders.Add("x-ibm-client-secret", "SENIN_SECRET_KEY");

            var shipmentPayload = new
            {
                referenceId = Guid.NewGuid().ToString("N"),
                senderCustName = "Firma A",
                senderAddress = "Test Mah. Cad. No:1, İstanbul",
                senderPhone1 = "02123456789",
                receiverName = "Ahmet Alıcı",
                receiverAddress = "Alıcı Mah. Cad. No:2, Ankara",
                receiverPhone1 = "05321234567",
                description = "Test gönderi açıklaması",
                cargoCount = 1,
                cargoType = 1
            };

            var shipmentContent = new StringContent(JsonSerializer.Serialize(shipmentPayload), Encoding.UTF8, "application/json");
            var shipmentResponse = await httpClient.PostAsync("https://api.mngkargo.com.tr/mngapi/api/Shipment/CreateShipment", shipmentContent);
            var shipmentResult = await shipmentResponse.Content.ReadAsStringAsync();

            return Json(JsonSerializer.Deserialize<object>(shipmentResult));
        }
        private class MngTokenResponse
        {
            public TokenData data { get; set; }

            public class TokenData
            {
                public string token { get; set; }
                public string expires_in { get; set; }
            }
        }

    }
}
