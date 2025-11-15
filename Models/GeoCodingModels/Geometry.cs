using System.Text.Json.Serialization;

namespace WebAppWeather.Models.GeoCodingModels
{
    public class Geometry
    {
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lng")]
        public double Lng { get; set; }
    }
}
