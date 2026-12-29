using System.ComponentModel.DataAnnotations;

namespace nutridet_ai_api.DTO
{
    public class NutritionConfirmationRequest : IValidatableObject
    {
        [Required]
        public string Decision { get; set; } = string.Empty;
        public OutputNutritionDto? Nutrition { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var normalized = Decision.Trim().ToLowerInvariant();
            if (normalized is not ("confirm" or "reject"))
            {
                yield return new ValidationResult(
                    "Decision must be either 'confirm' or 'reject'.",
                    new[] { nameof(Decision) });
            }

            if (normalized == "confirm" && Nutrition == null)
            {
                yield return new ValidationResult(
                    "Nutrition is required when decision is 'confirm'.",
                    new[] { nameof(Nutrition) });
            }
        }
    }
}
