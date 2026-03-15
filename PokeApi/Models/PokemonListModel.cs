namespace PokeApi.Models
{
    public class PokemonListModel
    {
        public int Count { get; set; }
        public string Next { get; set; }
        public string Previous { get; set; }
        public List<PokemonModel> Results { get; set; }
    }
}
