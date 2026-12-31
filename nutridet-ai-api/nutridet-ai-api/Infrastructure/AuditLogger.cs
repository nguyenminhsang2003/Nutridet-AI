namespace nutridet_ai_api.Infrastructure
{
    public sealed class AuditLogger : IAuditLogger
    {
        private readonly ILogger<AuditLogger> _logger;

        public AuditLogger(ILogger<AuditLogger> logger)
        {
            _logger = logger;
        }

        public void Record(string action, int? userId, string outcome, object? details = null)
        {
            _logger.LogInformation(
                "AUDIT action={Action} userId={UserId} outcome={Outcome} details={@Details}",
                action,
                userId,
                outcome,
                details);
        }
    }
}
