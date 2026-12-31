using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services
{
    public static class NutritionPortionCalculator
    {
        public static bool NeedsPortionConfirmation(OutputNutritionDto source)
        {
            ArgumentNullException.ThrowIfNull(source);
            source.NormalizeBasis();
            source.Validate();

            var labelBasis = source.basis;
            if (source.consumedBasis == NutritionBasisValues.Unknown)
            {
                return true;
            }

            var consumedBasis = source.consumedBasis;

            if (!IsCompatible(labelBasis, consumedBasis))
            {
                return true;
            }

            return consumedBasis switch
            {
                NutritionBasisValues.Unknown => true,
                NutritionBasisValues.Per100 => labelBasis == NutritionBasisValues.Per100
                    ? source.basisUnit switch
                    {
                        "g" => source.consumedAmountG is not > 0,
                        "ml" => source.consumedAmountMl is not > 0,
                        _ => true
                    }
                    : false,
                NutritionBasisValues.PerServing => source.consumedServings is not > 0,
                NutritionBasisValues.WholePack => labelBasis == NutritionBasisValues.Per100
                    ? !HasPackageAmount(source)
                    : labelBasis == NutritionBasisValues.PerServing && source.servingsPerContainer is not > 0,
                _ => false
            };
        }

        public static OutputNutritionDto ToConsumedPortion(OutputNutritionDto source)
        {
            ArgumentNullException.ThrowIfNull(source);
            source.NormalizeBasis();
            source.Validate();

            var labelBasis = source.basis;
            var consumedBasis = source.consumedBasis;
            if (consumedBasis == NutritionBasisValues.Unknown)
            {
                throw new ArgumentException("Consumed portion basis must be confirmed.");
            }

            if (!IsCompatible(labelBasis, consumedBasis))
            {
                throw new ArgumentException("Consumed basis is incompatible with the label basis.");
            }

            var multiplier = GetMultiplier(source, consumedBasis);

            if (multiplier is null)
            {
                throw new ArgumentException("The consumed quantity is required for this nutrition basis.");
            }

            if (multiplier == 1m)
            {
                source.sourceBasis = labelBasis;
                source.sourceBasisUnit = source.basisUnit;
                source.portionMultiplier = 1m;
                source.consumedBasis = consumedBasis;
                return source;
            }

            return new OutputNutritionDto
            {
                energyKcal = Scale(source.energyKcal, multiplier.Value),
                carbohydrateG = Scale(source.carbohydrateG, multiplier.Value),
                sugarG = Scale(source.sugarG, multiplier.Value),
                proteinG = Scale(source.proteinG, multiplier.Value),
                fatG = Scale(source.fatG, multiplier.Value),
                saturatedFatG = Scale(source.saturatedFatG, multiplier.Value),
                fiberG = Scale(source.fiberG, multiplier.Value),
                sodiumMg = Scale(source.sodiumMg, multiplier.Value),
                cholesterolMg = Scale(source.cholesterolMg, multiplier.Value),
                basis = consumedBasis,
                basisUnit = source.basisUnit,
                servingSizeG = source.servingSizeG,
                servingSizeMl = source.servingSizeMl,
                servingsPerContainer = source.servingsPerContainer,
                netWeightG = source.netWeightG,
                netVolumeMl = source.netVolumeMl,
                consumedBasis = consumedBasis,
                consumedAmountG = source.consumedAmountG,
                consumedAmountMl = source.consumedAmountMl,
                consumedServings = source.consumedServings,
                sourceBasis = labelBasis,
                sourceBasisUnit = source.basisUnit,
                portionMultiplier = multiplier
            };
        }

        public static string? GetConversionAssumption(OutputNutritionDto source, OutputNutritionDto consumed)
        {
            if (consumed.portionMultiplier is null or 1m)
            {
                return null;
            }

            var unit = source.basisUnit == NutritionBasisValues.Unknown ? "đơn vị" : source.basisUnit;
            return $"Đã quy đổi từ {source.basis} sang {consumed.consumedBasis} theo {consumed.portionMultiplier.Value:0.##} lần ({unit}).";
        }

        private static bool IsCompatible(string labelBasis, string consumedBasis)
        {
            return labelBasis switch
            {
                NutritionBasisValues.WholePack => consumedBasis == NutritionBasisValues.WholePack,
                NutritionBasisValues.Per100 => consumedBasis is NutritionBasisValues.Per100 or NutritionBasisValues.WholePack,
                NutritionBasisValues.PerServing => consumedBasis is NutritionBasisValues.PerServing or NutritionBasisValues.WholePack,
                _ => false
            };
        }

        private static bool HasPackageAmount(OutputNutritionDto source)
        {
            return source.basisUnit == "g" && source.netWeightG is > 0 ||
                   source.basisUnit == "ml" && source.netVolumeMl is > 0;
        }

        private static decimal? GetMultiplier(OutputNutritionDto source, string consumedBasis)
        {
            if (source.basis == NutritionBasisValues.WholePack)
            {
                return consumedBasis == NutritionBasisValues.WholePack ? 1m : null;
            }

            if (source.basis == NutritionBasisValues.Per100)
            {
                if (consumedBasis == NutritionBasisValues.WholePack)
                {
                    if (source.basisUnit == "g" && source.netWeightG is > 0)
                    {
                        return source.netWeightG.Value / 100m;
                    }

                    if (source.basisUnit == "ml" && source.netVolumeMl is > 0)
                    {
                        return source.netVolumeMl.Value / 100m;
                    }

                    return null;
                }

                if (consumedBasis == NutritionBasisValues.Per100)
                {
                    if (source.basisUnit == "g" && source.consumedAmountG is > 0)
                    {
                        return source.consumedAmountG.Value / 100m;
                    }

                    if (source.basisUnit == "ml" && source.consumedAmountMl is > 0)
                    {
                        return source.consumedAmountMl.Value / 100m;
                    }
                }

                return null;
            }

            if (source.basis == NutritionBasisValues.PerServing)
            {
                if (consumedBasis == NutritionBasisValues.WholePack)
                {
                    return source.servingsPerContainer is > 0
                        ? source.servingsPerContainer.Value
                        : null;
                }

                if (consumedBasis == NutritionBasisValues.PerServing)
                {
                    return source.consumedServings is > 0
                        ? source.consumedServings.Value
                        : null;
                }
            }

            return null;
        }

        private static decimal? Scale(decimal? value, decimal multiplier)
        {
            return value is null
                ? null
                : Math.Round(value.Value * multiplier, 2, MidpointRounding.AwayFromZero);
        }
    }
}
