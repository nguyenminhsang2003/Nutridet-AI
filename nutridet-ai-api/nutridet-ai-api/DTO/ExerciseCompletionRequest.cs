using System.ComponentModel.DataAnnotations;

namespace nutridet_ai_api.DTO
{
    public sealed class ExerciseCompletionRequest
    {
        [Required]
        public bool? IsDone { get; set; }
    }
}
