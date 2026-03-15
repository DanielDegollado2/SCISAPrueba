using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using PokeApi.Models;
using PokeApi.Models.Species;
using PokeApi.Services;
using System.Diagnostics;

namespace PokeApi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PokeApiService _pokeApiService;
        private readonly ExcelService _excelService;
        private readonly EmailService _emailService;

        //Inyección de los servicios
        public HomeController(ILogger<HomeController> logger, PokeApiService pokeApiService, ExcelService excelService, EmailService emailService)
        {
            _logger = logger;
            _pokeApiService = pokeApiService;
            _excelService = excelService;
            _emailService = emailService;
        }

        // Obtener lista de pokémons dependiendo del offset
        public async Task<IActionResult> Index(int page = 1, int offset = 0)
        {
            PokemonListModel result = await _pokeApiService.GetPokemonListAsync(offset);
            ViewData["CurrentPage"] = page;
            ViewData["CurrentOffset"] = offset;
            return View(result);
        }

        // Obtener pokémon por nombre
        public async Task<IActionResult> GetPokemonByName(string pokemonName)
        {
            if (string.IsNullOrWhiteSpace(pokemonName))
                return BadRequest("Se requiere el nombre del Pokémon");

            PokemonDetailsModel result = await _pokeApiService.GetPokemonByNameAsync(pokemonName);

            if (result == null)
            {
                return NotFound("No se encontro ese Pokémon");
            }

            return PartialView("_PokemonDetails", result);
        }
         
        // Obtener lista de especies de los pokémon
        public async Task<IActionResult> GetPokemonSpecies()
        {
            SpeciesListModel result = await _pokeApiService.GetPokemonSpeciesAsync();

            if (result == null)
            {
                return NotFound("No se encontraron especies");
            }

            return Json(result);
        }

        // Obtener lista de pokémon por especie
        public async Task<IActionResult> GetPokemonBySpecies(string species)
        {
            SpeciesPokemonListModel result = await _pokeApiService.GetPokemonBySpeciesAsync(species);

            if (result == null)
            {
                return NotFound("No se encontraron Pokémon de esa especie");
            }

            return PartialView("_PokemonFilteredList", result);
        }

        // Generar excel que contiene mas de un pokémon (Método de apoyo para ExportToExcel y SendEmail)
        private async Task<byte[]> GeneratePokemonExcel(int offset)
        {
            PokemonListModel pokemonList = await _pokeApiService.GetPokemonListAsync(offset);
            List<PokemonDetailsModel> pokemonDetailsList = new List<PokemonDetailsModel>();

            foreach (PokemonModel pokemon in pokemonList.Results)
            {
                PokemonDetailsModel pokemonDetails = await _pokeApiService.GetPokemonByNameAsync(pokemon.Name);
                if (pokemonDetails != null)
                    pokemonDetailsList.Add(pokemonDetails);
            }

            return await _excelService.ExportToExcel(pokemonDetailsList);
        }

        // Generar excel que contiene un solo pokémon (Método de apoyo para SendIndividualExcel)
        private async Task<byte[]> GenerateIndividualPokemonExcel(PokemonDetailsModel pokemon)
        {
            List<PokemonDetailsModel> pokemonDetailsList = new List<PokemonDetailsModel>();

            if (pokemon != null) {
                pokemonDetailsList.Add(pokemon); 
            }

            return await _excelService.ExportToExcel(pokemonDetailsList);
        }

        // Descarga de archivo excel
        public async Task<IActionResult> ExportToExcel(int offset = 0)
        {
            byte[] fileBytes = await GeneratePokemonExcel(offset);

            var stream = new MemoryStream(fileBytes);
            var fileName = $"pokemon_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        // Enviar correo con un archivo de excel adjunto conteniendo una lista de pokémon
        public async Task<IActionResult> SendEmail(string toEmail, string subject, int offset = 0)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(toEmail))
                    return BadRequest("El correo es requerido");

                byte[] fileBytes = await GeneratePokemonExcel(offset);
                var fileName = $"pokemon_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                await _emailService.SendEmail(toEmail, subject, fileBytes, fileName);
                return Ok("Correo enviado! (Revisar carpeta de spam)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al enviar el correo: {ex.Message}");
            }
        }

        // Enviar correo con un archivo de excel adjunto conteniendo un solo pokémon
        public async Task<IActionResult> SendIndividualEmail(string toEmail, string subject, string pokemonName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(toEmail))
                    return BadRequest("El correo es requerido");

                if (string.IsNullOrWhiteSpace(pokemonName))
                    return BadRequest("El nombre del Pokémon es requerido");

                PokemonDetailsModel pokemon = await _pokeApiService.GetPokemonByNameAsync(pokemonName);
                if (pokemon == null)
                    return NotFound("No se encontró ese Pokémon");

                byte[] fileBytes = await GenerateIndividualPokemonExcel(pokemon);
                var fileName = $"pokemon_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                await _emailService.SendEmail(toEmail, subject, fileBytes, fileName);
                return Ok("Correo enviado! (Revisar carpeta de spam)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al enviar el correo: {ex.Message}");
            }
        }
    }
}
