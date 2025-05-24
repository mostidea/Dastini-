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

    public interface ICargoService
    {
        Task<string> GetAccessTokenAsync();
        Task<object> CreateMNGBarcodeAsync(Guid orderId);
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

        public async Task<object> CreateMNGBarcodeAsync(Guid orderId)
        {
            try
            {
                var jwtToken = await GetAccessTokenAsync();
                var tokenObj = JsonSerializer.Deserialize<MngTokenResponse>(jwtToken);

                if (tokenObj == null || string.IsNullOrEmpty(tokenObj.jwt))
                    return new { success = false, message = "Token alınamadı." };

                var client = _httpClientFactory.CreateClient();
                var url = "https://testapi.mngkargo.com.tr/mngapi/api/barcodecmdapi/createbarcode";

                var body = new
                {
                    referenceId = "SIPARIS34567",
                    billOfLandingId = "İrsaliye 1",
                    isCOD = 0,
                    codAmount = 0,
                    packagingType = 2,
                    printReferenceBarcodeOnError = 0,
                    message = "Mesaj 1",
                    additionalContent1 = "",
                    additionalContent2 = "",
                    additionalContent3 = "",
                    additionalContent4 = "",
                    orderPieceList = new[]
                    {
                        new { barcode = "SIPARIS34567_PARCA1", desi = 2, kg = 1, content = "Parça açıklama 1" },
                        new { barcode = "SIPARIS34567_PARCA2", desi = 2, kg = 3, content = "Parça açıklama 2" }
                    }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("x-api-version", "1.0.0");
                request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
                request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenObj.jwt);
                request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return new { success = false, status = response.StatusCode, response = json };

                var result = JsonSerializer.Deserialize<MngBarcodeResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // 🟩 Siparişi bul ve bilgileri kaydet
                var order = await _unitOfWork.Repository<OrderMarket>().Entities
                    .FirstOrDefaultAsync(x => x.Id == orderId);

                if (order != null && result != null)
                {
                    order.TrackingNumber = result.shipmentId;
                    order.MngBarcode = result.barcodes?.FirstOrDefault()?.value;
                    order.CargoCompany = 1; // MNG Kargo
                    order.Shipped = true;

                    await _unitOfWork.Save(CancellationToken.None);
                }

                return result!;
            }
            catch (Exception ex)
            {
                return new { success = false, message = "Exception oluştu", detail = ex.Message };
            }
        }

        public class MngBarcodeResponse
        {
            public string referenceId { get; set; }
            public string invoiceId { get; set; }
            public string shipmentId { get; set; }
            public List<MngBarcode> barcodes { get; set; }
        }

        public class MngBarcode
        {
            public int pieceNumber { get; set; }
            public string value { get; set; }
        }
    }
}
