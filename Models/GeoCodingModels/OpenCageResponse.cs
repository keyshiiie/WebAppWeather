using System.Text.Json.Serialization;

namespace WebAppWeather.Models.GeoCodingModels
{
    public class OpenCageResponse
    {
        [JsonPropertyName("results")]
        public List<OpenCageResult>? Results { get; set; }
    }
}
