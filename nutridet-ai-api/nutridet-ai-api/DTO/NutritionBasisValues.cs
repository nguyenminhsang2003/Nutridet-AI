namespace nutridet_ai_api.DTO
{
    public static class NutritionBasisValues
    {
        public const string Per100 = "per100";
        public const string PerServing = "perServing";
        public const string WholePack = "wholePack";
        public const string Unknown = "unknown";

        public static string Normalize(string? value)
        {
            return value?.Trim().ToLowerInvariant() switch
            {
                "per100" or "per_100" or "per 100" or "per100g" or "per100ml" => Per100,
                "perserving" or "per_serving" or "per serving" => PerServing,
                "wholepack" or "whole_pack" or "whole package" or "perpackage" or "per package" => WholePack,
                "unknown" or "" or null => Unknown,
                _ => Unknown
            };
        }

        public static string NormalizeUnit(string? value)
        {
            return value?.Trim().ToLowerInvariant() switch
            {
                "g" or "gram" or "grams" => "g",
                "ml" or "milliliter" or "milliliters" => "ml",
                "unknown" or "" or null => Unknown,
                _ => Unknown
            };
        }
    }
}
