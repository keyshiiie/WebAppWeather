using System.Text.Json.Serialization;

namespace WebAppWeather.Models.GeoCodingModels
{
    public class OpenCageResult
    {
        [JsonPropertyName("components")]
        public Components? Components { get; set; }

        [JsonPropertyName("formatted")]
        public string? Formatted { get; set; }

        [JsonPropertyName("geometry")]
        public Geometry? Geometry { get; set; }

        [JsonPropertyName("confidence")]
        public int Confidence { get; set; }
    }
}
