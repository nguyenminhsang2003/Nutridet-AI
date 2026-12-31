using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public static class VietnamDateTimeMapper
    {
        public static DateTimeOffset ToOffset(DateTime localTime, IClock clock)
        {
            return clock.ToDateTimeOffset(localTime);
        }
    }
}
