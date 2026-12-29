using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services.IService
{
    public interface ILedgerService
    {
        Task<DailyLedgerDto> GetDailyAsync(int userId, DateTime date);
    }
}
