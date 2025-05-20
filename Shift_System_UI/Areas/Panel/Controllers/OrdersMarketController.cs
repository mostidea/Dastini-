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
using ShippingOrderDispatcher;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,Dealer")]
  public class OrdersMarketController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IOrderServiceMarket _OrderServiceMarket;

    public OrdersMarketController(IUnitOfWork unitOfWork, IOrderServiceMarket orderServiceMarket)
    {
      _UnitOfWork = unitOfWork;
      _OrderServiceMarket = orderServiceMarket;
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
      ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).ToListAsync();
      var orderDetails = await _OrderServiceMarket.GetOrderDetailsByIdAsync(id);
      var orderMarket = orderDetails.First().OrderMarket;
      var storeStockList = orderMarket.StoreId.HasValue ? await _UnitOfWork.Repository<ProductStockOfStore>().Entities.Where(x => x.StoreId == orderMarket.StoreId).ToListAsync() : new List<ProductStockOfStore>();
      var productVariantStockList = User.IsInRole("SuperAdmin") ? await _UnitOfWork.Repository<ProductVariant>().Entities.Where(x => orderDetails.Select(d => d.ProductVariantId).Distinct().Contains(x.Id)).ToListAsync() : new List<ProductVariant>();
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
      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District).Include(o => o.Address).ThenInclude(a => a.Neighbourhood).Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);
      if (!string.IsNullOrEmpty(order.TrackingNumber) && order.Shipped == true)
      {
        return BadRequest("Bu sipariş için zaten gönderi oluşturulmuş.");
      }

      //var cargoKey = order.OrderNumber ?? $"{DateTime.Now:yyMMdd}{order.Id.ToString("N").Substring(0, 4)}";
      var cargoKey = $"{DateTimeOffset.Now.ToUnixTimeMilliseconds()}";

      if (cargoCompany == 2)
      {
        var request = new createShipment
        {
          wsUserName = "4452G1183115706",
          wsPassword = "ZGY54pi0bB49G97K",
          //wsUserName = "YKTEST",
          //wsPassword = "YK",
          userLanguage = "TR",
          ShippingOrderVO = new[]
            {
                new ShippingOrderVO
                {
                    cargoKey = cargoKey,
                    invoiceKey = cargoKey,
                    receiverCustName = order.FullName ?? order.Address?.AppUser?.FullName,
                    receiverAddress = $"{order.AddressLine1 ?? order.Address?.AddressLine1}, {order.Neighbourhood?.Name}",
                    cityName = order.City?.Name ?? order.Address?.City?.Name,
                    townName = order.District?.Name ?? order.Address?.District?.Name,
                    receiverPhone1 = order.PhoneNumber ?? order.Address?.AppUser?.PhoneNumber,
                    cargoCount = 1,
                    desiSpecified = true,
                    desi = 3.5,
                    kgSpecified = true,
                    kg = 7.5
                }
            }
        };

        var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        var response = await client.createShipmentAsync(request);
        var result = response.createShipmentResponse.ShippingOrderResultVO;
        var actualCargoKey = result?.shippingOrderDetailVO?.FirstOrDefault()?.cargoKey;

        if (result.outFlag == "0")
        {
          order.TrackingNumber = cargoKey; // DİKKAT: bizim verdiğimiz kullanılmalı
          order.Shipped = true;
          order.CargoCompany = cargoCompany;
          await _UnitOfWork.Save(new CancellationToken());
        }

        return Ok(new
        {
          Success = result.outFlag == "0",
          Message = result.outResult,
          JobId = result.jobId,
          Details = result.shippingOrderDetailVO?.Select(x => new
          {
            x.cargoKey,
            x.errCode,
            x.errMessage
          })
        });
      }

      else if (cargoCompany == 1) // MNG KARGO
      {
        using var http = new HttpClient();

        var tokenUrl = "https://sandbox.mngkargo.com.tr/mngapi/api/token";
        http.DefaultRequestHeaders.Add("x-ibm-client-id", "34b28f3c2ff2");
        http.DefaultRequestHeaders.Add("x-ibm-client-secret", "U1wO1bE3dJ8hM8qR6aU6mS6jB5");

        var tokenRequest = new
        {
          customerNumber = "3095135131",
          password = "123Mng.123",
          identityType = 1
        };

        var tokenResponse = await http.PostAsJsonAsync(tokenUrl, tokenRequest);
        if (!tokenResponse.IsSuccessStatusCode)
          return BadRequest("MNG Token alınamadı.");

        var tokenJson = await tokenResponse.Content.ReadFromJsonAsync<MngTokenResponse>();
        //var token = tokenJson?.access_token;
        var token = "";

        if (string.IsNullOrEmpty(token))
          return BadRequest("MNG Token değeri boş döndü.");

        // Gönderi oluştur
        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var shipmentUrl = "https://sandbox.mngkargo.com.tr/mngapi/api/Shipment/CreateShipment";

        var shipmentRequest = new
        {
          ReferenceNo = cargoKey,
          CargoReceiverName = order.FullName ?? order.Address?.AppUser?.FullName,
          CargoReceiverAddress = $"{order.AddressLine1 ?? order.Address?.AddressLine1}, {order.Neighbourhood?.Name}",
          CargoReceiverCity = order.City?.Name ?? order.Address?.City?.Name,
          CargoReceiverTown = order.District?.Name ?? order.Address?.District?.Name,
          CargoReceiverPhoneNumber = order.PhoneNumber ?? order.Address?.AppUser?.PhoneNumber,
          Description = "Test Gönderisi",
          Barcode = cargoKey,
          ReturnDay = 1
        };

        var shipmentResponse = await http.PostAsJsonAsync(shipmentUrl, shipmentRequest);
        var shipmentRaw = await shipmentResponse.Content.ReadAsStringAsync();

        if (!shipmentResponse.IsSuccessStatusCode)
          return BadRequest("MNG gönderi oluşturulamadı: " + shipmentRaw);

        order.TrackingNumber = cargoKey;
        order.Shipped = true;
        order.CargoCompany = cargoCompany;
        await _UnitOfWork.Save(new CancellationToken());

        return Ok(new
        {
          Success = true,
          Message = "MNG gönderi oluşturuldu",
          Details = shipmentRaw
        });
      }

      return BadRequest("Desteklenmeyen kargo firması.");
    }

    [HttpPost]
    public async Task<IActionResult> GetZplContent(Guid orderId)
    {
      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District).Include(o => o.Address).ThenInclude(a => a.Neighbourhood).Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);

      if (order == null || !order.Shipped == true || string.IsNullOrEmpty(order.TrackingNumber))
        return BadRequest("Kargo bilgisi bulunamadı.");

      if (order.CargoCompany == 2) // Yurtiçi Kargo
      {
        var request = new createShipmentWithDelivery
        {
          wsUserName = "4452G1183115706",
          wsPassword = "ZGY54pi0bB49G97K",
          wsUserLanguage = "TR",
          XEDocument = new XEDocument
          {
            mainProdCode = "",
            totalCargoCount = 1,
            totalDesi = 3.5,
            totalWeight = 7.5,
            personGiver = "Mağaza Yetkilisi",
            shipmentContent = "Ürün",
            description = "Sipariş Gönderisi"
          },
          XEReferenceKeys = new XEReferenceKeys
          {
            cargoKey = order.TrackingNumber,
            invoiceKey = order.TrackingNumber
          },
          XESender = new XESender
          {
            senderCustId = "1183115706", // müşteri kodu
            senderAddressId = "4452"     // çıkış birim kodu
          },
          XEReceiver = new XEReceiver
          {
            custName = order.FullName ?? order.Address?.AppUser?.FullName,
            address = $"{order.AddressLine1 ?? order.Address?.AddressLine1}, {order.Neighbourhood?.Name}",
            cityId = order.City?.Id.ToString(),
            townName = order.District?.Name,
            phone = order.PhoneNumber ?? order.Address?.AppUser?.PhoneNumber
          }
        };

        var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        var response = await client.createShipmentWithDeliveryAsync(request);
        var zpl = response?.createShipmentWithDeliveryResponse?.XEDocumentResponse?.docCargoV2Array?.FirstOrDefault()?.docCargoZpl;

        if (string.IsNullOrEmpty(zpl))
          return BadRequest("ZPL çıktısı alınamadı.");

        return Ok(new { zpl });
      }

      else if (order.CargoCompany == 1) // MNG Kargo
      {
        // MNG için ZPL çıktısı doğrudan servisle alınamıyor (API dökümanında ZPL endpoint’i yok)
        return BadRequest("MNG Kargo için ZPL çıktısı desteklenmiyor.");
      }

      return BadRequest("Geçersiz kargo firması.");
    }

    [HttpPost]
    public async Task<IActionResult> QueryShipment(string cargoKey)
    {
      var request = new queryShipmentDetail
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0bB49G97K",
        wsLanguage = "TR",
        keys = new[] { cargoKey },
        keyType = 0, // cargoKey
        addHistoricalData = true,
        onlyTracking = false
      };
      var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);
      var response = await client.queryShipmentDetailAsync(request);
      var result = response.queryShipmentDetailResponse.ShipmentDeliveryResultVO;
      return Ok(result);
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
