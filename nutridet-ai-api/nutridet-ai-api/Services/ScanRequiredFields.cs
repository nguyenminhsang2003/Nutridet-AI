namespace nutridet_ai_api.Services
{
    public static class ScanRequiredFields
    {
        public static readonly string[] CoreNutritionFields =
        {
            "energyKcal",
            "sugarG"
        };

        public static bool NeedsConfirmation(IEnumerable<string> missingFields)
        {
            var missing = missingFields.ToHashSet(StringComparer.OrdinalIgnoreCase);
            return CoreNutritionFields.Any(missing.Contains);
        }
    }
}
