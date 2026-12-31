namespace nutridet_ai_api.Services.IService
{
    public interface IScanImageStorageService
    {
        Task<string> SaveAsync(
            Stream content,
            string contentType,
            int userId,
            CancellationToken cancellationToken = default);
        Task<byte[]> ReadAsync(string imageUrl, CancellationToken cancellationToken = default);
    }
}
