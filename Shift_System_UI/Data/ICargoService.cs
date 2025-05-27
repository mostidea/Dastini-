using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Data
{
  public class MngTokenResponse
  {
    public string jwt { get; set; }
    public string refreshToken { get; set; }
    public string jwtExpireDate { get; set; }
    public string refreshTokenExpireDate { get; set; }
  }
  public class MngCreateOrderItem
  {
    public string orderInvoiceId { get; set; }
    public string orderInvoiceDetailId { get; set; }
    public string shipperBranchCode { get; set; }
    public string referenceId { get; set; }
  }
  public class MngBarcodePiece
  {
    public int pieceNumber { get; set; }
    public string value { get; set; } // ZPL
    public string barcode { get; set; }
  }

  public class MngBarcodeResponse
  {
    public string referenceId { get; set; }
    public string invoiceId { get; set; }
    public string shipmentId { get; set; }
    public List<MngBarcodePiece> barcodes { get; set; }
    public string referenceBarcodeOnError { get; set; }
  }

  public class MngCreateOrderResponse
  {
    public string referenceId { get; set; }
    public string shipmentId { get; set; }
    public string invoiceId { get; set; }
  }

  public interface ICargoService
  {
    Task<string> GetAccessTokenAsync();
    Task<MngCreateOrderItem?> CreateMNGOrderAsync(Guid orderId);
    Task<List<MngBarcodeResponse>?> CreateMNGBarcodeZplAsync(Guid orderId);
    Task<bool> CancelMNGOrderAsync(string referenceId);
    Task<string?> TrackMNGShipmentAsync(string referenceId);

  }

  public class CargoService : ICargoService
  {
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpClientFactory _httpClientFactory;

    public CargoService(IUnitOfWork unitOfWork, IHttpClientFactory httpClientFactory)
    {
      _unitOfWork = unitOfWork;
      _httpClientFactory = httpClientFactory;
    }

    public async Task<string> GetAccessTokenAsync()
    {
      var client = _httpClientFactory.CreateClient();
      var url = "https://testapi.mngkargo.com.tr/mngapi/api/token";

      var body = new
      {
        customerNumber = "3095135131",
        password = "3095135131..!!",
        identityType = 1
      };

      var request = new HttpRequestMessage(HttpMethod.Post, url);
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
      request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

      var response = await client.SendAsync(request);
      return await response.Content.ReadAsStringAsync();
    }

    public async Task<MngCreateOrderItem?> CreateMNGOrderAsync(Guid orderId)
    {
      var token = await GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<MngTokenResponse>(token);
      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return null;

      // ✅ Eksik olan satırlar:
      var url = "https://testapi.mngkargo.com.tr/mngapi/api/standardcmdapi/createOrder";
      var client = _httpClientFactory.CreateClient(); // <-- eksikti

      var order = await _unitOfWork.Repository<OrderMarket>().Entities
          .Include(x => x.OrderDetailMarkets)
          .Include(x => x.AppUser)
          .FirstOrDefaultAsync(x => x.Id == orderId);

      if (order == null)
        return null;

      // 🔄 Dinamik değerler üretelim
      var referenceId = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{order.Id.ToString().Substring(0, 4)}";
      var barcode = referenceId;

      var payload = new
      {
        order = new
        {
          referenceId = referenceId,
          barcode = barcode,
          billOfLandingId = order.OrderNumber ?? "IRS-001",
          isCOD = 0,
          codAmount = 0,
          shipmentServiceType = 1,
          packagingType = 1,
          content = "İçerik 1",
          smsPreference1 = 1,
          smsPreference2 = 0,
          smsPreference3 = 0,
          paymentType = 1,
          deliveryType = 1,
          description = "Açıklama 1",
          marketPlaceShortCode = "",
          marketPlaceSaleCode = "",
          pudoId = ""
        },
        orderPieceList = new[]
          {
            new {
                barcode = "SIPARIS34567_PARCA1",
                desi = 2,
                kg = 1,
                content = "Parça açıklama 1"
            },
            new {
                barcode = "SIPARIS34567_PARCA2",
                desi = 2,
                kg = 3,
                content = "Parça açıklama 2"
            }
        },
        recipient = new
        {
          customerId = 58513278,
          refCustomerId = "",
          cityCode = 0,
          cityName = "",
          districtName = "",
          districtCode = 0,
          address = "",
          bussinessPhoneNumber = "",
          email = "",
          taxOffice = "",
          taxNumber = "",
          fullName = "",
          homePhoneNumber = "",
          mobilePhoneNumber = ""
        }
      };

      var request = new HttpRequestMessage(HttpMethod.Post, url);
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.jwt);
      request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

      var response = await client.SendAsync(request);
      var responseContent = await response.Content.ReadAsStringAsync();

      var resultList = JsonSerializer.Deserialize<List<MngCreateOrderItem>>(responseContent);
      return resultList?.FirstOrDefault();
    }

    public async Task<List<MngBarcodeResponse>?> CreateMNGBarcodeZplAsync(Guid orderId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.Include(x => x.OrderDetailMarkets).FirstOrDefaultAsync(x => x.Id == orderId);

      if (order == null || string.IsNullOrEmpty(order.MNGReferenceId))
        return null;

      if (!string.IsNullOrEmpty(order.MNGZplContentJson))
      {
        try
        {
          return JsonSerializer.Deserialize<List<MngBarcodeResponse>>(order.MNGZplContentJson);
        }
        catch
        {
        }
      }

      // 🔐 Token al
      var token = await GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<MngTokenResponse>(token);
      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return null;

      // 🔧 Barkod talep verisi
      var payload = new
      {
        referenceId = order.MNGReferenceId,
        billOfLandingId = order.OrderNumber ?? "İrsaliye 1",
        isCOD = 0,
        codAmount = 0,
        packagingType = 2,
        printReferenceBarcodeOnError = 0,
        message = "Gönderi barkodları",
        additionalContent1 = "",
        additionalContent2 = "",
        additionalContent3 = "",
        additionalContent4 = "",
        orderPieceList = new[]
        {
      new
      {
        barcode = $"{order.MNGReferenceId}_PARCA1",
        desi = 2,
        kg = 1,
        content = "Toplu gönderi açıklaması"
      }
    }
      };

      // 🔌 API isteği
      var client = _httpClientFactory.CreateClient();
      var request = new HttpRequestMessage(HttpMethod.Post, "https://testapi.mngkargo.com.tr/mngapi/api/barcodecmdapi/createbarcode");
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.jwt);
      request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

      var response = await client.SendAsync(request);
      var json = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
        throw new Exception($"MNG Barkod API Hatası: {json}");

      var result = JsonSerializer.Deserialize<List<MngBarcodeResponse>>(json);

      // ✅ Barkod verisini JSON olarak OrderMarket'a kaydet
      order.MNGZplContentJson = json;
      order.MNGBarcoded = true;
      await _unitOfWork.Save(new CancellationToken());

      return result;
    }

    public async Task<bool> CancelMNGOrderAsync(string referenceId)
    {
      var token = await GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<MngTokenResponse>(token);
      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return false;

      var client = _httpClientFactory.CreateClient();
      var request = new HttpRequestMessage(HttpMethod.Put, $"https://testapi.mngkargo.com.tr/mngapi/api/standardcmdapi/cancelorder/{referenceId}");
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.jwt);

      var response = await client.SendAsync(request);
      return response.IsSuccessStatusCode;
    }

    public async Task<string?> TrackMNGShipmentAsync(string referenceId)
    {
      var order = await _unitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.MNGReferenceId == referenceId);
      if (order == null)
        return null;

      var token = await GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<MngTokenResponse>(token);
      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return null;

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

      return response.IsSuccessStatusCode ? json : null;
    }

  }
}
