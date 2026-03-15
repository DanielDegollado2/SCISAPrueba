using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using OfficeOpenXml;
using PokeApi.Models;
using PokeApi.Models.Species;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace PokeApi.Services
{
    public class PokeApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        // Inyección de HttpClient para hacer llamadas a API y de options para mapear respuesta a modelos sin que tome en cuenta las mayusculas
        public PokeApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // Servicio para obtener lista de pokémon en base a offset
        public async Task<PokemonListModel> GetPokemonListAsync(int offset)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"pokemon?offset={offset}&limit=20");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<PokemonListModel>(json, _options);
        }

        // Servicio para obtener pokémon por nombre
        public async Task<PokemonDetailsModel>  GetPokemonByNameAsync(string name)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"pokemon/{name}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<PokemonDetailsModel>(json, _options);
        }

        // Servicio para obtener lista de especies de pokémon
        public async Task<SpeciesListModel> GetPokemonSpeciesAsync()
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"pokemon-species?limit=1025");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<SpeciesListModel>(json, _options);
        }

        // Servicio para obtener lista de pokémon por especie
        public async Task<SpeciesPokemonListModel> GetPokemonBySpeciesAsync(string species)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"pokemon-species/{species}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<SpeciesPokemonListModel>(json, _options);
        }
    }
}
