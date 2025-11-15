using System.Text.Json.Serialization;

namespace WebAppWeather.Models.GeoCodingModels
{
    public class Components
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("continent")]
        public string? Continent { get; set; }

        [JsonPropertyName("country_code")]
        public string? Country_Code { get; set; }

    }
}
