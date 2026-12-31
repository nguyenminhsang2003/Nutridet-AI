using System.ComponentModel.DataAnnotations;

namespace nutridet_ai_api.DTO
{
    public sealed class RegisterRequest
    {
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Name { get; set; }
    }

    public sealed class ChangePasswordRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
