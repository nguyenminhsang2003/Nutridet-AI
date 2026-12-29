using nutridet_ai_api.Models;

namespace nutridet_ai_api.DTO
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Result { get; set; }
        public User? User { get; set; }
    }

    public class FilterInvoke
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Page { get; set; } = 1;
        public int? PageSize { get; set; } = 10;

        // Legacy aliases kept for old Angular query binding.
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime? startDate { get => StartDate; set => StartDate = value; }
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime? endDate { get => EndDate; set => EndDate = value; }
        [System.Text.Json.Serialization.JsonIgnore]
        public int? page { get => Page; set => Page = value; }
        [System.Text.Json.Serialization.JsonIgnore]
        public int? pageSize { get => PageSize; set => PageSize = value; }
    }
}
