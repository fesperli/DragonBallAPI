using System.Text.Json.Serialization;

namespace ExConsumoAPI.Models
{
    public class DragonBallApi
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("ki")]
        public string? Ki { get; set; }
        [JsonPropertyName("race")]
        public string Race { get; set; }

        [JsonPropertyName("maxKi")]
        public string MaxKi { get; set; }

        [JsonPropertyName("gender")]
        public string Gender { get; set; }
    }
}
