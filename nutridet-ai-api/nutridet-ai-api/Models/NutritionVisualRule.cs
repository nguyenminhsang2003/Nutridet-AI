using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace nutridet_ai_api.Models
{
    public class NutritionVisualRule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nutrient { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal ReferenceAmount { get; set; }

        [StringLength(50)]
        public string VisualName { get; set; } = string.Empty;
        [Column(TypeName = "timestamp without time zone")] 
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
    }
}
