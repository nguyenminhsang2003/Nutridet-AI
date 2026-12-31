namespace nutridet_ai_api.Services.IService
{
    public interface IClock
    {
        DateTime Now { get; }
        DateTime UtcNow { get; }
        DateTimeOffset ToDateTimeOffset(DateTime localTime);
    }
}
