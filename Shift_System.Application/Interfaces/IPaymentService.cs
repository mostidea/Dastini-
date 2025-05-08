using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Shift_System.Application.Interfaces
{
    public class PaymentResultViewModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string OrderId { get; set; }
        public string TransactionId { get; set; }
        public string BankResponseMessage { get; set; }
    }

    public class ThreeDSessionResultResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string OrderId { get; set; }
        public string TransactionId { get; set; }
        public int InstallmentCount { get; set; }
        public string BankResponseCode { get; set; }
        public string BankResponseMessage { get; set; }
        public string AuthCode { get; set; }
        public string HostReferenceNumber { get; set; }
    }
    public class PaymentFormModel
    {
        public string CardHolderName { get; set; }
        public string CardNo { get; set; }
        public string ExpireDate { get; set; }
        public string Cvv { get; set; }
        public int Amount { get; set; }
    }
    public interface IPaymentService
    {
        Task<string> InitThreeDSessionAsync(PaymentFormModel model);
        Task<string> GetProcessCardHtmlAsync(PaymentFormModel model, string threeDSessionId);
        Task<ThreeDSessionResultResponse> CheckThreeDSessionResultAsync(string threeDSessionId);
    }

    public class PapelPaymentService : IPaymentService
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "https://pf-payment-external-uat.papel.com.tr";
        private const string Pass = "3RUXRPJQSD";
        private const string ClientId = "100513";
        private const string ApiUser = "apiUser580";
        private const string Rnd = "123456";
        private const string CallbackUrl = "https://pf-merchant-papel-uat.papel.com.tr/payment-status/";
        //private const string CallbackUrl = "http://104.247.163.183:7081/Payment/payment-status";

        public PapelPaymentService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> InitThreeDSessionAsync(PaymentFormModel model)
        {
            string timeSpan = DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss");
            string hashInput = $"{Pass}{ClientId}{ApiUser}{Rnd}{timeSpan}";
            string hash = Convert.ToBase64String(SHA512.HashData(Encoding.UTF8.GetBytes(hashInput)));

            var requestBody = new
            {
                orderId = GenerateOrderId(),
                amount = model.Amount,
                currency = 949,
                installmentCount = 0,
                callbackUrl = CallbackUrl,
                description = "",
                echo = "",
                language = "tr-TR",
                extraParameters = "",
                clientId = int.Parse(ClientId),
                apiUser = ApiUser,
                rnd = Rnd,
                timeSpan,
                hash
            };

            var response = await _http.PostAsync($"{BaseUrl}/api/Payment/ThreeDPayment",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
                throw new Exception("ThreeDSession alınamadı");

            var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("ThreeDSessionId").GetString();
        }

        public async Task<string> GetProcessCardHtmlAsync(PaymentFormModel model, string sessionId)
        {
            var cardForm = new
            {
                disableDeliveryForm = 0,
                customerCity = 34,
                customerDistrict = 1,
                multiplePaymentId = 0,
                campaignCode = 0,
                customerName = model.CardHolderName.Split(' ')[0],
                customerSurname = model.CardHolderName.Split(' ').Length > 1 ? model.CardHolderName.Split(' ')[1] : "Test",
                customerAddress = "Test Address",
                customerEmail = "test@example.com",
                customerGsm = "5300000000",
                cardNo = model.CardNo,
                cvv = model.Cvv,
                expireDate = model.ExpireDate,
                threeDSessionId = sessionId,
                cardHolderName = model.CardHolderName,
                amount = model.Amount,
                language = "tr-TR",
                customerTotal = model.Amount.ToString(),
                customerDesc = "Sipariş Ödemesi",
                installmentCount = 0,
                useSavedCard = false,
                forceSaveCard = false,
                token = "",
                userId = 0,
                cardId = "",
                clientIpAddress = "127.0.0.1" // mobilde IP alınmalı
            };

            var cardContent = new StringContent(JsonSerializer.Serialize(cardForm), Encoding.UTF8, "application/json");
            var htmlResp = await _http.PostAsync($"{BaseUrl}/api/Payment/ProcessCardForm", cardContent);
            return await htmlResp.Content.ReadAsStringAsync();
        }
        public async Task<ThreeDSessionResultResponse> CheckThreeDSessionResultAsync(string threeDSessionId)
        {
            string timeSpan = DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss");
            string hashInput = $"{Pass}{ClientId}{ApiUser}{Rnd}{timeSpan}";
            string hash = Convert.ToBase64String(SHA512.HashData(Encoding.UTF8.GetBytes(hashInput)));

            var request = new
            {
                clientId = int.Parse(ClientId),
                apiUser = ApiUser,
                rnd = Rnd,
                timeSpan,
                hash,
                threeDSessionId = threeDSessionId,
                language = "tr-TR"
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync($"{BaseUrl}/api/Payment/ThreeDSessionResult", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<ThreeDSessionResultResponse>(responseContent);
        }


        private static string GenerateOrderId()
        {
            var random = new Random();
            return string.Concat(Enumerable.Range(0, 14).Select(_ => random.Next(0, 10).ToString()));
        }
    }
}
