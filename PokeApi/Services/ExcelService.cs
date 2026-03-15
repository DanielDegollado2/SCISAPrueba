using OfficeOpenXml;
using PokeApi.Models;

namespace PokeApi.Services
{
    public class ExcelService
    {
        // Servicio para crear archivos Excel
        public async Task<byte[]> ExportToExcel(List<PokemonDetailsModel> pokemonDetailsList)
        {
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Pokemon");

            // Definición de columnas principales
            sheet.Cells[1, 1].Value = "Name";
            sheet.Cells[1, 2].Value = "Height";
            sheet.Cells[1, 3].Value = "Weight";
            sheet.Cells[1, 4].Value = "Abilities";
            sheet.Cells[1, 5].Value = "Types";

            // Definición de filas con informacion de una lista de tipo PokemonDetailsModel
            for (int i = 0; i < pokemonDetailsList.Count; i++)
            {
                sheet.Cells[i + 2, 1].Value = pokemonDetailsList[i].Name;
                sheet.Cells[i + 2, 2].Value = pokemonDetailsList[i].Height;
                sheet.Cells[i + 2, 3].Value = pokemonDetailsList[i].Weight;
                sheet.Cells[i + 2, 4].Value = string.Join(", ", pokemonDetailsList[i].Abilities.Select(a => a.Ability.Name));
                sheet.Cells[i + 2, 5].Value = string.Join(", ", pokemonDetailsList[i].Types.Select(t => t.Type.Name));
            }

            return package.GetAsByteArray();
        }
    }
}
