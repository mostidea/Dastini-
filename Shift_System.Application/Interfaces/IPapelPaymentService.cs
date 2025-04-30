using System.Net.Http.Json;

namespace Shift_System.Application.Interfaces
{
  public class ProcessCardFormRequest
  {
    public int DisableDeliveryForm { get; set; } = 0;
    public int CustomerCity { get; set; } = 0;
    public int CustomerDistrict { get; set; } = 0;
    public int MultiplePaymentId { get; set; } = 0;
    public int CampaignCode { get; set; } = 0;
    public string CardNo { get; set; }
    public string CVV { get; set; }
    public string ExpireDate { get; set; }
    public string CardHolderName { get; set; }
    public string Language { get; set; } = "tr-TR";
    public string ThreeDSessionId { get; set; }
  }
  public class ThreeDPaymentRequest
  {
    public string OrderId { get; set; }
    public int Amount { get; set; }
    public int Currency { get; set; } = 949;
    public int InstallmentCount { get; set; } = 0;
    public string CallbackUrl { get; set; }
    public string Description { get; set; } = "";
    public string Echo { get; set; } = "";
    public string Language { get; set; } = "tr-TR";
    public string ExtraParameters { get; set; } = "";
    public int ClientId { get; set; }
    public string ApiUser { get; set; }
    public string Rnd { get; set; }
    public string TimeSpan { get; set; }
    public string Hash { get; set; }
  }

  public interface IPapelPaymentService
  {
    Task<string> StartThreeDPaymentAsync();
    Task<string> ProcessCardFormAsync(string threeDSessionId);
  }

  public class PapelPaymentService : IPapelPaymentService
  {
    private readonly HttpClient _httpClient;
    private const string ApiUser = "apiUser425";
    private const int ClientId = 100425;
    private const string Rnd = "123456";
    private const string Pass = "JQHRNRY362";

    public PapelPaymentService(HttpClient httpClient)
    {
      _httpClient = httpClient;
    }

    public async Task<string> StartThreeDPaymentAsync()
    {
      string timespan = GetTimeSpan();
      string hash = CalculateHash($"{Pass}{ClientId}{ApiUser}{Rnd}{timespan}");
      string orderId = GenerateRandomOrderId();

      var request = new ThreeDPaymentRequest
      {
        OrderId = orderId,
        Amount = 1000,
        CallbackUrl = "https://pf-merchant-papel-uat.papel.com.tr/payment-status/",
        ClientId = ClientId,
        ApiUser = ApiUser,
        Rnd = Rnd,
        TimeSpan = timespan,
        Hash = hash
      };

      var response = await _httpClient.PostAsJsonAsync("https://pf-payment-external-uat.papel.com.tr/api/Payment/ThreeDPayment", request);
      var json = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
      return json?["threeDSessionId"];
    }
    
    public async Task<string> ProcessCardFormAsync(string threeDSessionId)
    {
      var request = new ProcessCardFormRequest
      {
        CardNo = "5521010140829928",
        CVV = "691",
        ExpireDate = "12/29",
        CardHolderName = "Test Kullanıcısı",
        ThreeDSessionId = threeDSessionId
      };

      var response = await _httpClient.PostAsJsonAsync("https://pf-payment-external-uat.papel.com.tr/api/Payment/ProcessCardForm", request);
      return await response.Content.ReadAsStringAsync(); // HTML
    }

    private static string GetTimeSpan()
    {
      return DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss");
    }

    private static string GenerateRandomOrderId()
    {
      return Guid.NewGuid().ToString("N").Substring(0, 14);
    }

    private static string CalculateHash(string input)
    {
      using var sha = System.Security.Cryptography.SHA512.Create();
      var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
      return Convert.ToBase64String(bytes);
    }
  }
}
