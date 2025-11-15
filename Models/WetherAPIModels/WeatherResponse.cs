using System.Text.Json.Serialization;

namespace WebAppWeather.Models.WetherAPIModels
{
    public class WeatherResponse
    {
        [JsonPropertyName("location")]
        public Location? Location { get; set; }

        [JsonPropertyName("current")]
        public Current? Current { get; set; }

        [JsonPropertyName("forecast")]
        public Forecast? Forecast { get; set; }
    }
}
