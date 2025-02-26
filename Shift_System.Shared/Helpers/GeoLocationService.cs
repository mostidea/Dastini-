using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace Shift_System.Shared.Helpers
{
    public class GeoLocationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeoLocationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GOOGLEAPI:APIKEY"];
        }

        public async Task<(double Latitude, double Longitude)?> GetCoordinatesAsync(string address)
        {
            var encodedAddress = Uri.EscapeDataString(address);
            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={_apiKey}";

            var response = await _httpClient.GetStringAsync(url);
            var json = JObject.Parse(response);

            if (json["status"].ToString() == "OK")
            {
                var location = json["results"][0]["geometry"]["location"];
                double lat = location["lat"].ToObject<double>();
                double lng = location["lng"].ToObject<double>();

                return (lat, lng);
            }
            return null;
        }
    }
}