using System.Text;
using System.Text.Json;

namespace Shift_System.Application.Interfaces
{
    public class ThreeDInitRequest
    {
        public string OrderId { get; set; }
        public int Amount { get; set; }
        public int Currency { get; set; }
        public int InstallmentCount { get; set; }
        public string CallbackUrl { get; set; }
        public string Description { get; set; }
        public string Echo { get; set; }
        public string Language { get; set; }
        public string ExtraParameters { get; set; }
        public int ClientId { get; set; }
        public string ApiUser { get; set; }
        public string Rnd { get; set; }
        public string TimeSpan { get; set; }
        public string Hash { get; set; }
    }

    public class ThreeDInitResponse
    {
        public string ThreeDSessionId { get; set; }
    }

    public class ThreeDSessionResultRequest
    {
        public int ClientId { get; set; }
        public string ApiUser { get; set; }
        public string Rnd { get; set; }
        public string TimeSpan { get; set; }
        public string Hash { get; set; }
        public string ThreeDSessionId { get; set; }
        public string Language { get; set; }
    }

    public class ProcessCardFormRequest
    {
        public int DisableDeliveryForm { get; set; }
        public int CustomerCity { get; set; }
        public int CustomerDistrict { get; set; }
        public int MultiplePaymentId { get; set; }
        public int CampaignCode { get; set; }
        public string CardNo { get; set; }
        public string Cvv { get; set; }
        public string ExpireDate { get; set; }
        public string CardHolderName { get; set; }
        public string Language { get; set; }
        public string ThreeDSessionId { get; set; }
    }

    public interface IPaymentService
    {
        Task<string> InitThreeDAsync();
        Task<string> ProcessCardFormAsync(string threeDSessionId);
        Task<string> CheckThreeDSessionResultAsync(string threeDSessionId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;

        public PaymentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> InitThreeDAsync()
        {
            string pass = "3RUXRPJQSD";
            string clientId = "100513";
            string user = "apiUser580";
            string rnd = "123456";

            var now = DateTime.UtcNow.AddHours(3);
            var timeSpan = now.ToString("yyyyMMddHHmmss");

            var hashInput = $"{pass}{clientId}{user}{rnd}{timeSpan}";

            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(hashInput));
            var hash = Convert.ToBase64String(hashBytes);

            var randomOrderId = new Random().Next(100000000, 999999999).ToString();

            var request = new ThreeDInitRequest
            {
                OrderId = randomOrderId,
                Amount = 1000,
                Currency = 949,
                InstallmentCount = 0,
                CallbackUrl = "https://pf-merchant-papel-uat.papel.com.tr/payment-status/",
                Description = "",
                Echo = "",
                Language = "tr-TR",
                ExtraParameters = "",
                ClientId = int.Parse(clientId),
                ApiUser = user,
                Rnd = rnd,
                TimeSpan = timeSpan,
                Hash = hash
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://pf-payment-external-uat.papel.com.tr/api/Payment/ThreeDPayment", content);

            if (!response.IsSuccessStatusCode)
                throw new Exception("ThreeD başlatma başarısız.");

            var responseContent = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ThreeDInitResponse>(responseContent);

            return result.ThreeDSessionId;
        }

        public async Task<string> ProcessCardFormAsync(string threeDSessionId)
        {
            var request = new ProcessCardFormRequest
            {
                DisableDeliveryForm = 0,
                CustomerCity = 0,
                CustomerDistrict = 0,
                MultiplePaymentId = 0,
                CampaignCode = 0,
                CardNo = "5521010140829928",
                Cvv = "691",
                ExpireDate = "12/29",
                CardHolderName = "Test Kullanıcısı",
                Language = "tr-TR",
                ThreeDSessionId = threeDSessionId
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://pf-payment-external-uat.papel.com.tr/api/Payment/ProcessCardForm", content);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Kart gönderme işlemi başarısız.");

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> CheckThreeDSessionResultAsync(string threeDSessionId)
        {
            string pass = "3RUXRPJQSD";
            string clientId = "100513";
            string user = "apiUser580";
            string rnd = "123456";
            var now = DateTime.UtcNow.AddHours(3);
            var timeSpan = now.ToString("yyyyMMddHHmmss");

            var hashInput = $"{pass}{clientId}{user}{rnd}{timeSpan}";
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(hashInput));
            var hash = Convert.ToBase64String(hashBytes);

            var request = new ThreeDSessionResultRequest
            {
                ClientId = int.Parse(clientId),
                ApiUser = user,
                Rnd = rnd,
                TimeSpan = timeSpan,
                Hash = hash,
                ThreeDSessionId = threeDSessionId,
                Language = "tr-TR"
            };
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://pf-payment-external-uat.papel.com.tr/api/Payment/ThreeDSessionResult", content);

            if (!response.IsSuccessStatusCode)
                throw new Exception("3D Sonuç sorgulama başarısız.");

            return await response.Content.ReadAsStringAsync();
        }

    }
}
