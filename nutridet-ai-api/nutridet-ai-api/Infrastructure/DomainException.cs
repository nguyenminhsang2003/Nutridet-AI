namespace nutridet_ai_api.Infrastructure
{
    public sealed class DomainException : Exception
    {
        public DomainException(string message, string code = "domain_rule_failed")
            : base(message)
        {
            Code = code;
        }

        public string Code { get; }
    }
}
