using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutridet_ai_api.Models
{
    public class OutputNutritionExcercise
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int OutputNutritionId { get; set; }

        [MaxLength(50)]
        public string Nutrient { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal? OriginalValue { get; set; }

        [MaxLength(100)]
        public string Excercise { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal? ExcerciseValue { get; set; }

        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        public bool IsDone { get; set; } = false;

        public OutputNutrition OutputNutrition { get; set; } = null!;
    }
}
