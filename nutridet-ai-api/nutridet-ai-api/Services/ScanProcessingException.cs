namespace nutridet_ai_api.Services
{
    public sealed class ScanProcessingException : Exception
    {
        public ScanProcessingException(string? internalReason)
            : base(internalReason)
        {
        }
    }
}
