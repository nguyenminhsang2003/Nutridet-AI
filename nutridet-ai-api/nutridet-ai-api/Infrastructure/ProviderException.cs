namespace nutridet_ai_api.Infrastructure
{
    public sealed class ProviderException : Exception
    {
        public ProviderException(string code, string message, Exception? innerException = null)
            : base(message, innerException)
        {
            Code = code;
        }

        public string Code { get; }
        public bool IsTimeout { get; init; }
    }
}
