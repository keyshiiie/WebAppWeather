using System.Text.Json.Serialization;

namespace WebAppWeather.Models.GeoCodingModels
{
    public class Root
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latutude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }


}
