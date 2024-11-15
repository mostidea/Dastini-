using Shift_System.Application.DTOs;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Interfaces.Repositories;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Shift_System.Infrastructure.Services
{
    public class CargoService : ICargoService
    {
        private readonly HttpClient _httpClient;
        private readonly ICargoRepository _cargoRepository;

        public CargoService(HttpClient httpClient, ICargoRepository cargoRepository)
        {
            _httpClient = httpClient;
            _cargoRepository = cargoRepository;
        }

        public async Task<CargoStatusDto> GetCargoStatusAsync(string trackingNumber, string carrierCode)
        {
            // Kargo firmasının bilgilerini veritabanından al
            var carrier = await _cargoRepository.GetByCodeAsync(carrierCode);
            if (carrier == null)
                throw new Exception("Kargo firması bulunamadı.");

            // Kargo firmasının API URL'sini ve kimlik bilgilerini kullanarak API isteği yap
            var url = $"{carrier.ApiBaseUrl}/track/{trackingNumber}";
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", carrier.ApiKey);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var cargoStatus = JsonSerializer.Deserialize<CargoStatusDto>(responseContent);

            return cargoStatus;
        }
    }

}
