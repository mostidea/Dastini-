using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Shift_System.WebAPI.Controllers
{
    public class PapelCallbackDto
    {
        public string OrderId { get; set; }
        public string TransactionId { get; set; }
        public string BankResponseCode { get; set; }
        public string BankResponseMessage { get; set; }
        public int RequestStatus { get; set; }
        public int MdStatus { get; set; }
        public string Hash { get; set; }
        public string HashParams { get; set; }
    }

    public class PapelSettings
    {
        public string ApiUrl { get; set; }
        public string ApiUser { get; set; }
        public string ApiPassword { get; set; }
        public string ClientId { get; set; }
        public string CallbackUrl { get; set; }
    }

    public class PaymentResponseDto
    {
        public string ThreeDSessionId { get; set; }
        public string TransactionId { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }

    public class PaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly PapelSettings _papelSettings;

        public PaymentService(HttpClient httpClient, IOptions<PapelSettings> papelSettings)
        {
            _httpClient = httpClient;
            _papelSettings = papelSettings.Value;
        }

        public async Task<PaymentResponseDto> StartThreeDPaymentAsync(long amount, string orderId, int installmentCount = 0)
        {
            string rnd = new Random().Next(100000, 999999).ToString();
            string timeSpan = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            string hash = GenerateHash(_papelSettings.ApiPassword, _papelSettings.ClientId, _papelSettings.ApiUser, rnd, timeSpan);

            var requestBody = new
            {
                clientId = _papelSettings.ClientId,
                apiUser = _papelSettings.ApiUser,
                rnd = rnd,
                timeSpan = timeSpan,
                hash = hash,
                callbackUrl = _papelSettings.CallbackUrl,
                amount = amount,
                currency = 949, // TL
                installmentCount = installmentCount,
                orderId = orderId // 🔥 BURAYA sipariş numaranı ekliyoruz
            };

            var jsonBody = JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_papelSettings.ApiUrl, httpContent);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Papel ödeme isteği başarısız: {response.StatusCode}");

            var responseContent = await response.Content.ReadAsStringAsync();
            var paymentResponse = JsonSerializer.Deserialize<PaymentResponseDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return paymentResponse;
        }

        private string GenerateHash(string apiPassword, string clientId, string apiUser, string rnd, string timeSpan)
        {
            var hashString = $"{apiPassword}{clientId}{apiUser}{rnd}{timeSpan}";
            using var sha512 = SHA512.Create();
            var bytes = Encoding.UTF8.GetBytes(hashString);
            var hashBytes = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }
    }

    public class PapelCallbackValidator
    {
        private readonly PapelSettings _settings;

        public PapelCallbackValidator(IOptions<PapelSettings> settings)
        {
            _settings = settings.Value;
        }

        public bool ValidateHash(PapelCallbackDto callback)
        {
            var hashString = $"{_settings.ApiPassword}{callback.OrderId}{callback.MdStatus}{callback.BankResponseCode}{callback.BankResponseMessage}{callback.RequestStatus}";
            using var sha512 = SHA512.Create();
            var bytes = Encoding.UTF8.GetBytes(hashString);
            var hashBytes = sha512.ComputeHash(bytes);
            var calculatedHash = Convert.ToBase64String(hashBytes);

            return calculatedHash == callback.Hash;
        }
    }
}
