using System.Text.Json;
using WebAppWeather.Models.GeoCodingModels;

namespace WebAppWeather.Services
{
    public interface IGeoCoordinetesService
    {
        Task<List<Root>> GetListPlacesByNameAsync(string namePlace);
    }
    public class GeoCoordinatesService : IGeoCoordinetesService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;
        public GeoCoordinatesService(IHttpClientFactory httpClientFactory, IConfiguration configuration) 
        { 
            _httpClientFactory = httpClientFactory;
            _apiKey = configuration["OpenCage:ApiKey"] ?? throw new ArgumentNullException("OpenCage:ApiKey не инициализирован");

        }
        public async Task<List<Root>> GetListPlacesByNameAsync(string namePlace)
        {
            var httpClient = _httpClientFactory.CreateClient();

            var query = Uri.EscapeDataString($"{namePlace} Россия");
            var url = $"https://api.opencagedata.com/geocode/v1/json?q={query}&key={_apiKey}&limit=15&language=ru";

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var openCageResponse = JsonSerializer.Deserialize<OpenCageResponse>(json, options);

            if (openCageResponse == null || openCageResponse.Results == null)
            {
                throw new Exception("Ошибка при десериализации данных геокодера OpenCage.");
            }

            var results = openCageResponse.Results.Select(r => new Root
            {
                Name = r.Formatted ?? r.Components?.State ?? r.Components?.City ?? r.Components?.Country,
                Latitude = r.Geometry?.Lat ?? 0,
                Longitude = r.Geometry?.Lng ?? 0
            }).ToList();


            return results;
        }

    }
}
