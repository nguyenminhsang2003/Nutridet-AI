using System.Text.Json;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Services
{
    public static class NutritionDtoMapper
    {
        public static OutputNutritionDto FromScan(ScanImage scan)
        {
            if (!string.IsNullOrWhiteSpace(scan.ParsedNutritionJson))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<OutputNutritionDto>(scan.ParsedNutritionJson);
                    if (parsed != null)
                    {
                        parsed.NormalizeBasis();
                        return parsed;
                    }
                }
                catch (JsonException)
                {
                    // Fall back to the normalized database columns for legacy rows.
                }
            }

            return new OutputNutritionDto
            {
                energyKcal = scan.OutputNutrition?.EnergyKcal,
                carbohydrateG = scan.OutputNutrition?.CarbohydrateG,
                sugarG = scan.OutputNutrition?.SugarG,
                proteinG = scan.OutputNutrition?.ProteinG,
                fatG = scan.OutputNutrition?.FatG,
                saturatedFatG = scan.OutputNutrition?.SaturatedFatG,
                fiberG = scan.OutputNutrition?.FiberG,
                sodiumMg = scan.OutputNutrition?.SodiumMg,
                cholesterolMg = scan.OutputNutrition?.CholesterolMg,
                basis = NutritionBasisValues.WholePack,
                basisUnit = NutritionBasisValues.Unknown,
                portionMultiplier = 1m
            };
        }
    }
}
