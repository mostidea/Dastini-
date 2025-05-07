using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace Shift_System.Application.Interfaces
{
    public class PapelPaymentService
    {
        private const string ApiUrl = "https://pf-payment-external-uat.papel.com.tr/api/Payment/ThreeDPayment";
        private const string ClientId = "100513";
        private const string ApiUser = "apiUser580";
        private const string ApiPass = "3RUXRPJQSD";

        public async Task<ThreeDPaymentResponse> StartThreeDPayment(decimal amount)
        {
            var rnd = new Random().Next(100000, 999999).ToString();
            var timeSpan = DateTime.Now.ToString("yyyyMMddHHmmss");
            var hash = CreateHash(ApiPass + ClientId + ApiUser + rnd + timeSpan);

            var request = new
            {
                clientId = ClientId,
                apiUser = ApiUser,
                rnd = rnd,
                timeSpan = timeSpan,
                hash = hash,
                //callbackUrl = "https://yourwebsite.com/Home/Callback", // Mutlaka kendi domainine göre düzenle
                callbackUrl = "http://104.247.163.183:7081/Home/Callback",
                orderId = "",
                amount = (long)amount,
                currency = 949,
                installmentCount = 0
            };

            using var http = new HttpClient();
            var response = await http.PostAsJsonAsync(ApiUrl, request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ThreeDPaymentResponse>();
                return result;
            }

            return new ThreeDPaymentResponse { Code = -1, Message = "Papel bağlantı hatası" };
        }

        private string CreateHash(string input)
        {
            using var sha = SHA512.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }
    }

    public class ThreeDPaymentResponse
    {
        public string ThreeDSessionId { get; set; }
        public string TransactionId { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }
}
