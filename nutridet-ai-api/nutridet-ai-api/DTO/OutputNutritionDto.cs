namespace nutridet_ai_api.DTO
{
    public class OutputNutritionDto
    {
        public decimal? energyKcal { get; set; }
        public decimal? carbohydrateG { get; set; }
        public decimal? sugarG { get; set; }
        public decimal? proteinG { get; set; }
        public decimal? fatG { get; set; }
        public decimal? saturatedFatG { get; set; }
        public decimal? fiberG { get; set; }
        public decimal? sodiumMg { get; set; }
        public decimal? cholesterolMg { get; set; }

        public string basis { get; set; } = NutritionBasisValues.Unknown;
        public string basisUnit { get; set; } = NutritionBasisValues.Unknown;
        public decimal? servingSizeG { get; set; }
        public decimal? servingSizeMl { get; set; }
        public decimal? servingsPerContainer { get; set; }
        public decimal? netWeightG { get; set; }
        public decimal? netVolumeMl { get; set; }
        public string consumedBasis { get; set; } = NutritionBasisValues.Unknown;
        public decimal? consumedAmountG { get; set; }
        public decimal? consumedAmountMl { get; set; }
        public decimal? consumedServings { get; set; }
        public string sourceBasis { get; set; } = NutritionBasisValues.Unknown;
        public string sourceBasisUnit { get; set; } = NutritionBasisValues.Unknown;
        public decimal? portionMultiplier { get; set; }

        public void Validate()
        {
            var values = new[]
            {
                energyKcal, carbohydrateG, sugarG, proteinG, fatG,
                saturatedFatG, fiberG, sodiumMg, cholesterolMg,
                servingSizeG, servingSizeMl, servingsPerContainer, netWeightG, netVolumeMl,
                consumedAmountG, consumedAmountMl, consumedServings, portionMultiplier
            };

            if (values.Any(value => value < 0))
            {
                throw new ArgumentException("Nutrition values cannot be negative.");
            }

            basis = NutritionBasisValues.Normalize(basis);
            basisUnit = NutritionBasisValues.NormalizeUnit(basisUnit);
            consumedBasis = NutritionBasisValues.Normalize(consumedBasis);
            sourceBasis = NutritionBasisValues.Normalize(sourceBasis);
            sourceBasisUnit = NutritionBasisValues.NormalizeUnit(sourceBasisUnit);

            if (servingsPerContainer is <= 0 || servingSizeG is <= 0 || servingSizeMl is <= 0 ||
                netWeightG is <= 0 || netVolumeMl is <= 0 || consumedServings is <= 0 ||
                consumedAmountG is <= 0 || consumedAmountMl is <= 0)
            {
                throw new ArgumentException("Serving, package and consumed quantities must be greater than zero.");
            }
        }

        public void NormalizeBasis()
        {
            basis = NutritionBasisValues.Normalize(basis);
            basisUnit = NutritionBasisValues.NormalizeUnit(basisUnit);
            consumedBasis = NutritionBasisValues.Normalize(consumedBasis);
            sourceBasis = NutritionBasisValues.Normalize(sourceBasis);
            sourceBasisUnit = NutritionBasisValues.NormalizeUnit(sourceBasisUnit);
        }
    }
}
