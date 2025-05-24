using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using ShippingOrderDispatcher;

namespace Shift_System_UI.Data
{
  public interface ICargoService
  {
    Task<(bool Success, string Message, object Result)> CreateMNGShipmentAsync(Guid orderId);
    Task<(bool Success, string Message, object Result)> CreateYurticiShipmentAsync(Guid orderId);
    Task<(bool Success, string Zpl)> GetYurticiZplAsync(Guid orderId);
    Task<(bool Success, string Zpl)> GetMNGZplAsync(string barcode); // 👈 BURAYI EKLE

    Task<object> QueryShipmentAsync(string cargoKey);
  }

  public class CargoService : ICargoService
  {
    private readonly IUnitOfWork _unitOfWork;

    public CargoService(IUnitOfWork unitOfWork)
    {
      _unitOfWork = unitOfWork;
    }

    public async Task<(bool Success, string Message, object Result)> CreateMNGShipmentAsync(Guid orderId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District).Include(o => o.Address).ThenInclude(a => a.Neighbourhood).Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);

      if (order == null)
        return (false, "Sipariş bulunamadı", null);

      var cargoKey = $"{DateTimeOffset.Now.ToUnixTimeMilliseconds()}";

      using var httpClient = new HttpClient();

      // Token alma
      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      var tokenRequest = new
      {
        customerNumber = "3095135131",
        password = "123Mng.123",
        identityType = 1
      };

      var tokenContent = new StringContent(JsonSerializer.Serialize(tokenRequest), Encoding.UTF8, "application/json");
      var tokenResponse = await httpClient.PostAsync("https://testapi.mngkargo.com.tr/mngapi/api/token", tokenContent);
      var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

      var tokenData = JsonSerializer.Deserialize<MngTokenResponse>(tokenJson);
      var token = tokenData?.jwt;

      if (string.IsNullOrEmpty(token)) return (false, "Token alınamadı - gelen cevap: " + tokenJson, null);

      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      var shipmentRequest = new
      {
        ReferenceNo = cargoKey,
        Barcode = cargoKey,
        CargoReceiverName = order.FullName ?? order.Address?.AppUser?.FullName,
        CargoReceiverAddress = $"{order.AddressLine1 ?? order.Address?.AddressLine1}, {order.Neighbourhood?.Name}",
        CargoReceiverCity = order.City?.Name,
        CargoReceiverTown = order.District?.Name,
        CargoReceiverPhoneNumber = order.PhoneNumber ?? order.Address?.AppUser?.PhoneNumber,
        Description = "Online Sipariş",
        ReturnDay = 1
      };

      var shipmentContent = new StringContent(JsonSerializer.Serialize(shipmentRequest), Encoding.UTF8, "application/json");
      var shipmentResponse = await httpClient.PostAsync("https://sandbox.mngkargo.com.tr/mngapi/api/createbarcode", shipmentContent);
      var shipmentRaw = await shipmentResponse.Content.ReadAsStringAsync();

      if (shipmentRaw.TrimStart().StartsWith("<")) return (false, "MNG servisinden geçersiz cevap alındı", shipmentRaw);

      if (!shipmentResponse.IsSuccessStatusCode) return (false, "Gönderi oluşturulamadı", shipmentRaw);

      order.TrackingNumber = cargoKey;
      order.Shipped = true;
      order.CargoCompany = 1;
      await _unitOfWork.Save(new CancellationToken());

      return (true, "MNG Kargo gönderisi oluşturuldu", shipmentRaw);
    }
    public async Task<(bool Success, string Zpl)> GetMNGZplAsync1(string barcode)
    {
      using var httpClient = new HttpClient();

      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      // Eğer gerekiyorsa Bearer Token da burada alınabilir

      var content = new StringContent(JsonSerializer.Serialize(new { Barcode = barcode }), Encoding.UTF8, "application/json");
      var response = await httpClient.PostAsync("https://testapi.mngkargo.com.tr/mngapi/api/barcodecmdapi/createbarcode", content); // endpoint örnek
      var responseString = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
        return (false, null);

      // Geri dönen ZPL label
      return (true, responseString);
    }

    public class MngBarcodeResponse
    {
      public string ReferenceId { get; set; }
      public string InvoiceId { get; set; }
      public string ShipmentId { get; set; }
      public List<BarcodeItem> Barcodes { get; set; }

      public class BarcodeItem
      {
        public int PieceNumber { get; set; }
        public string Value { get; set; }
      }
    }





    //YENİ MNG ETİKET
    public async Task<(bool Success, string Message, MngBarcodeResponse Response)> CreateMNGBarcodeAsync(Guid orderId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District)
          .Include(o => o.Address).ThenInclude(a => a.Neighbourhood).Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);

      if (order == null) return (false, "Sipariş bulunamadı", null);

      var cargoKey = $"{DateTimeOffset.Now.ToUnixTimeMilliseconds()}";

      using var httpClient = new HttpClient();

      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      var tokenRequest = new
      {
        customerNumber = "3095135131",
        password = "123Mng.123",
        identityType = 1
      };

      var tokenContent = new StringContent(JsonSerializer.Serialize(tokenRequest), Encoding.UTF8, "application/json");
      var tokenResponse = await httpClient.PostAsync("https://testapi.mngkargo.com.tr/mngapi/api/token", tokenContent);
      var tokenJson = await tokenResponse.Content.ReadAsStringAsync();

      var tokenData = JsonSerializer.Deserialize<MngTokenResponse>(tokenJson);
      var token = tokenData?.jwt;

      if (string.IsNullOrEmpty(token)) return (false, "Token alınamadı - gelen cevap: " + tokenJson, null);

      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      var shipmentRequest = new
      {
        ReferenceNo = cargoKey,
        Barcode = cargoKey,
        CargoReceiverName = order.FullName ?? order.Address?.AppUser?.FullName,
        CargoReceiverAddress = $"{order.AddressLine1 ?? order.Address?.AddressLine1}, {order.Neighbourhood?.Name}",
        CargoReceiverCity = order.City?.Name,
        CargoReceiverTown = order.District?.Name,
        CargoReceiverPhoneNumber = order.PhoneNumber ?? order.Address?.AppUser?.PhoneNumber,
        Description = "Online Sipariş",
        ReturnDay = 1
      };

      var shipmentContent = new StringContent(JsonSerializer.Serialize(shipmentRequest), Encoding.UTF8, "application/json");
      var shipmentResponse = await httpClient.PostAsync("https://sandbox.mngkargo.com.tr/mngapi/api/createbarcode", shipmentContent);
      var shipmentRaw = await shipmentResponse.Content.ReadAsStringAsync();

      if (!shipmentResponse.IsSuccessStatusCode) return (false, "Gönderi oluşturulamadı", null);

      var barcodeResponse = JsonSerializer.Deserialize<MngBarcodeResponse>(shipmentRaw);

      order.TrackingNumber = cargoKey;
      order.Shipped = true;
      order.CargoCompany = 1;
      await _unitOfWork.Save(new CancellationToken());

      return (true, "MNG Barkod oluşturuldu", barcodeResponse);
    }

    public async Task<(bool Success, string Zpl)> GetMNGZplAsync(string barcode)
    {
      using var httpClient = new HttpClient();

      httpClient.DefaultRequestHeaders.Clear();
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      httpClient.DefaultRequestHeaders.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      httpClient.DefaultRequestHeaders.Add("X-Api-Version", "1.0.0");

      var content = new StringContent(JsonSerializer.Serialize(new { Barcode = barcode }), Encoding.UTF8, "application/json");
      var response = await httpClient.PostAsync("https://testapi.mngkargo.com.tr/mngapi/api/barcodecmdapi/createbarcode", content);
      var responseString = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
        return (false, null);

      return (true, responseString);
    }
    //YENİ MNG ETİKET






    public async Task<(bool Success, string Message, object Result)> CreateYurticiShipmentAsync(Guid orderId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District)
          .Include(o => o.Address).ThenInclude(a => a.Neighbourhood).Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);
      if (order == null)
        return (false, "Sipariş bulunamadı", null);
      var cargoKey = $"{DateTimeOffset.Now.ToUnixTimeMilliseconds()}";
      var request = new createShipment
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0b849G97K",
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
                        cityName = order.City?.Name,
                        townName = order.District?.Name,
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
      if (result.outFlag == "0")
      {
        order.TrackingNumber = cargoKey;
        order.Shipped = true;
        order.CargoCompany = 2;
        await _unitOfWork.Save(new CancellationToken());
      }
      return (result.outFlag == "0", result.outResult, result.shippingOrderDetailVO);
    }
    public async Task<(bool Success, string Zpl)> GetYurticiZplAsync(Guid orderId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Address).ThenInclude(a => a.City).Include(o => o.Address).ThenInclude(a => a.District).Include(o => o.Address).ThenInclude(a => a.Neighbourhood)
          .Include(o => o.Address).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(o => o.Id == orderId);

      if (order == null || !order.Shipped == true || string.IsNullOrEmpty(order.TrackingNumber))
        return (false, null);

      var request = new createShipmentWithDelivery
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0b849G97K",
        //wsUserName = "YKTEST",
        //wsPassword = "YK",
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
          senderCustId = "1183115706",
          senderAddressId = "4452"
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
      var zpl = response.createShipmentWithDeliveryResponse.XEDocumentResponse?.docCargoV2Array?.FirstOrDefault()?.docCargoZpl;

      return string.IsNullOrEmpty(zpl) ? (false, null) : (true, zpl);
    }

    public async Task<object> QueryShipmentAsync(string cargoKey)
    {
      var request = new queryShipmentDetail
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0b849G97K",
        wsLanguage = "TR",
        keys = new[] { cargoKey },
        keyType = 0,
        addHistoricalData = true,
        onlyTracking = false
      };

      var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);
      var response = await client.queryShipmentDetailAsync(request);
      return response.queryShipmentDetailResponse.ShipmentDeliveryResultVO;
    }

    private class MngTokenResponse
    {
      public string jwt { get; set; }
    }

  }
}
