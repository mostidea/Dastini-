using Microsoft.Extensions.Configuration;

namespace Shift_System.Application.Interfaces
{
    public interface ISmsService
    {
        Task<string> SendSmsAsync(string phone, string message);
    }
    public class SmsService : ISmsService
    {
        private readonly string _apiUrl;
        private readonly string _user;
        private readonly string _password;

        public SmsService(IConfiguration configuration)
        {
            var smsSettings = configuration.GetSection("SmsSettings");
            _apiUrl = smsSettings.GetValue<string>("ApiUrl");
            _user = smsSettings.GetValue<string>("User");
            _password = smsSettings.GetValue<string>("Password");
        }

        public async Task<string> SendSmsAsync(string phone, string message)
        {
            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(message))
            {
                return "Telefon numarası ve mesaj metni boş olamaz.";
            }

            string encodedMessage = Uri.EscapeDataString(message);
            string requestUrl = $"{_apiUrl}?user={_user}&password={_password}&gsm={phone}&text={encodedMessage}";

            using var client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(requestUrl);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            return $"SMS gönderiminde hata oluştu. HTTP Kodu: {response.StatusCode}";
        }
    }
}
