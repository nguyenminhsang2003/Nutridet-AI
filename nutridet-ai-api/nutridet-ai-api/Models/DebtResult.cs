using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutridet_ai_api.Models
{
    public class DebtResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DebtResultId { get; set; }

        public int OutputNutritionId { get; set; }

        [MaxLength(50)]
        public string RuleVersion { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal SugarCubes { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal WorkoutMinutes { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal HealthDamageScore { get; set; }

        [MaxLength(20)]
        public string FeedbackLevel { get; set; } = "low";

        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;

        public OutputNutrition OutputNutrition { get; set; } = null!;
    }
}
