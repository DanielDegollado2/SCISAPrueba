using System.Text.Json.Serialization;

namespace PokeApi.Models.Sprites
{
    public class SpriteModel
    {
        [JsonPropertyName("front_default")]
        public string FrontDefault { get; set; }

        [JsonPropertyName("back_default")]
        public string BackDefault { get; set; }
    }
}
