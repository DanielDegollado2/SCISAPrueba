using PokeApi.Models.Abilities;
using PokeApi.Models.Sprites;
using PokeApi.Models.Types;

namespace PokeApi.Models
{
    public class PokemonDetailsModel
    {
        public string Name { get; set; }
        public List<AbilitySlotModel> Abilities { get; set; }
        public SpriteModel Sprites { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public List<TypeSlotModel> Types { get; set; }
    }
}
