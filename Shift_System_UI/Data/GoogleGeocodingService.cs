using System.Text.Json;

namespace Shift_System_UI.Data
{
    public class GoogleGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GoogleGeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GOOGLEAPI:APIKEY"]; // API Key'i appsettings.json'dan al
        }

        public async Task<(double? Latitude, double? Longitude)> GetCoordinatesAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return (null, null);

            string requestUri = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={_apiKey}";

            var response = await _httpClient.GetAsync(requestUri);
            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Google API Response: " + json);

            if (!response.IsSuccessStatusCode)
                return (null, null);

            var data = JsonSerializer.Deserialize<GeocodingResponse>(json);

            var location = data?.Results?.FirstOrDefault()?.Geometry?.Location;
            return location != null ? (location.Lat, location.Lng) : (null, null);
        }

    }

    // Google API Response Model
    public class GeocodingResponse
    {
        public List<Result> Results { get; set; }
    }

    public class Result
    {
        public Geometry Geometry { get; set; }
    }

    public class Geometry
    {
        public Location Location { get; set; }
    }

    public class Location
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

}
