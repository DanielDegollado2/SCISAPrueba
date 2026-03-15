namespace PokeApi.Models.Species
{
    public class SpeciesListModel
    {
        public int Count { get; set; }
        public string Next { get; set; }
        public string Previous { get; set; }
        public List<SpeciesModel> Results { get; set; }
    }
}
