using System.Text.Json.Serialization;

namespace PokeApi.Models.Species
{
    public class VarietyModel
    {
        [JsonPropertyName("is_default")]
        public bool IsDefault { get; set; }
        public PokemonModel Pokemon { get; set; }
    }
}
