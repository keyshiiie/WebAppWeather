using System.Text.Json.Serialization;

namespace WebAppWeather.Models.WetherAPIModels
{
    public class Condition
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("icon")]
        public string? Icon { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }

        public string? IconFullUrl => Icon != null && Icon.StartsWith("//") ? "https:" + Icon : Icon;
    }
}
