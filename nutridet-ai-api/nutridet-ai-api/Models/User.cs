using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace nutridet_ai_api.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [MaxLength(255)]
        public string? Email { get; set; }

        [MaxLength(255)]
        [JsonIgnore]
        public string? Password { get; set; }

        [MaxLength(150)]
        public string? Name { get; set; }

        [MaxLength(20)]
        public string? Role { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;

        public ICollection<ScanImage> ScanImages { get; set; } = new List<ScanImage>();
    }
}
