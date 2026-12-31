using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutridet_ai_api.Models
{
    public class ScanImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScanImageId { get; set; }

        public int UserId { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [MaxLength(50)]
        public string? AiProvider { get; set; }

        [MaxLength(100)]
        public string? AiModel { get; set; }

        [MaxLength(50)]
        public string? PromptVersion { get; set; }

        [Column(TypeName = "text")]
        public string? RawTextResponse { get; set; }

        [Column(TypeName = "text")]
        public string? ParsedNutritionJson { get; set; }

        [Column(TypeName = "text")]
        public string? AssumptionsJson { get; set; }

        [Column(TypeName = "text")]
        public string? MissingFieldsJson { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal? AiConfidence { get; set; }

        [MaxLength(20)]
        public string? ConfidenceStatus { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = ScanStatuses.Processing;

        [MaxLength(500)]
        public string? FailureReason { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;

        [Column(TypeName = "timestamp without time zone")]
        public DateTime? CompletedAt { get; set; }

        public bool IsDelete { get; set; } = false;

        public User User { get; set; } = null!;

        public OutputNutrition? OutputNutrition { get; set; }
    }
}
