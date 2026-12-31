using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public sealed class VietnamClock : IClock
    {
        private readonly TimeZoneInfo _timeZone;

        public VietnamClock(IOptions<TimeZoneOptions> options)
        {
            _timeZone = ResolveTimeZone(options.Value.Id);
        }

        public DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _timeZone);
        public DateTime UtcNow => DateTime.UtcNow;

        public DateTimeOffset ToDateTimeOffset(DateTime localTime)
        {
            var unspecified = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
            return new DateTimeOffset(unspecified, _timeZone.GetUtcOffset(unspecified));
        }

        private static TimeZoneInfo ResolveTimeZone(string id)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
            catch (InvalidTimeZoneException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
        }
    }
}
