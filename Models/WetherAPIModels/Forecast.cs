using System.Text.Json.Serialization;

namespace WebAppWeather.Models.WetherAPIModels
{
    public class Forecast
    {
        [JsonPropertyName("forecastday")]
        public List<ForecastDay>? ForecastDay { get; set; }
    }

}
