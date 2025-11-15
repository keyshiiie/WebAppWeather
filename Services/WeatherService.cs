using System.Globalization;
using System.Text.Json;
using WebAppWeather.Models.WetherAPIModels;

namespace WebAppWeather.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetCurrentWeatherAsync(double lat, double lon);
        Task<WeatherResponse> GetWeatherForecastAsync(double lat, double lon);
    }
    public class WeatherService : IWeatherService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;

        public WeatherService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey = configuration["WeatherApi:ApiKey"] ?? throw new ArgumentNullException("WeatherApi:ApiKey не инициализирован");
        }

        public async Task<WeatherResponse> GetCurrentWeatherAsync(double lat, double lon)
        {
            var latStr = lat.ToString(CultureInfo.InvariantCulture);
            var lonStr = lon.ToString(CultureInfo.InvariantCulture);

            var httpClient = _httpClientFactory.CreateClient();
            var url = $"http://api.weatherapi.com/v1/current.json?key={_apiKey}&q={latStr},{lonStr}&aqi=no&lang=ru";

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(json, options);
            if (weatherResponse == null)
            {
                throw new Exception("Ошибка при десериализации данных о погоде");
            }
            return weatherResponse;
        }

        public async Task<WeatherResponse> GetWeatherForecastAsync(double lat, double lon)
        {
            var latStr = lat.ToString(CultureInfo.InvariantCulture);
            var lonStr = lon.ToString(CultureInfo.InvariantCulture);

            var httpClient = _httpClientFactory.CreateClient();
            var url = $"http://api.weatherapi.com/v1/forecast.json?key={_apiKey}&q={latStr},{lonStr}&days=7&aqi=no&alerts=no&lang=ru";

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(json, options);
            if (weatherResponse == null) 
            {
                throw new Exception("");
            }
            return weatherResponse;
        }
    }
}
