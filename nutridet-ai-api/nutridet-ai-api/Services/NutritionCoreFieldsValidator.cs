using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services
{
    public static class NutritionCoreFieldsValidator
    {
        public static bool HasDebtEngineInputs(OutputNutritionDto nutrition)
        {
            ArgumentNullException.ThrowIfNull(nutrition);
            return nutrition.energyKcal is not null && nutrition.sugarG is not null;
        }

        public static void EnsureDebtEngineInputs(OutputNutritionDto nutrition)
        {
            if (!HasDebtEngineInputs(nutrition))
            {
                throw new ArgumentException(
                    "energyKcal and sugarG are required before calculating the Debt Engine.");
            }
        }
    }
}
