using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public sealed class ScanImageStorageService : IScanImageStorageService
    {
        private static readonly IReadOnlyDictionary<string, string> ExtensionsByContentType =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["image/jpeg"] = ".jpg",
                ["image/png"] = ".png",
                ["image/webp"] = ".webp"
            };

        private readonly StorageOptions _options;
        private readonly IWebHostEnvironment _environment;

        public ScanImageStorageService(
            IOptions<StorageOptions> options,
            IWebHostEnvironment environment)
        {
            _options = options.Value;
            _environment = environment;
        }
        public async Task<string> SaveAsync(
            Stream content,
            string contentType,
            int userId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(content);
            if (userId <= 0)
            {
                throw new ArgumentException("userId must be positive.", nameof(userId));
            }
            if (!ExtensionsByContentType.TryGetValue(contentType, out var extension))
            {
                throw new ArgumentException("Unsupported image content type.", nameof(contentType));
            }
            var directory = GetDirectory();
            Directory.CreateDirectory(directory);

            var fileName = $"{userId}_{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(directory, fileName);
            try
            {
                await using var file = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 81920,
                    useAsync: true);
                await content.CopyToAsync(file, cancellationToken);
            }
            catch
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                throw;
            }
            return $"{_options.PublicBasePath.TrimEnd('/')}/{fileName}";
        }

        public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return Task.CompletedTask;
            }

            var publicBasePath = _options.PublicBasePath.TrimEnd('/');
            if (!imageUrl.StartsWith($"{publicBasePath}/", StringComparison.OrdinalIgnoreCase))
            {
                return Task.CompletedTask;
            }

            var fileName = imageUrl[(publicBasePath.Length + 1)..];
            if (fileName.Contains('/') || fileName.Contains('\\') ||
                fileName is "." or ".." || Path.GetFileName(fileName) != fileName)
            {
                return Task.CompletedTask;
            }

            var filePath = Path.Combine(GetDirectory(), fileName);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public async Task<byte[]> ReadAsync(string imageUrl, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var filePath = ResolveFilePath(imageUrl);
            if (filePath == null || !System.IO.File.Exists(filePath))
            {
                throw new FileNotFoundException("Stored scan image was not found.");
            }

            return await System.IO.File.ReadAllBytesAsync(filePath, cancellationToken);
        }

        private string? ResolveFilePath(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return null;
            }

            var publicBasePath = _options.PublicBasePath.TrimEnd('/');
            if (!imageUrl.StartsWith($"{publicBasePath}/", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var fileName = imageUrl[(publicBasePath.Length + 1)..];
            if (fileName.Contains('/') || fileName.Contains('\\') ||
                fileName is "." or ".." || Path.GetFileName(fileName) != fileName)
            {
                return null;
            }

            return Path.Combine(GetDirectory(), fileName);
        }

        private string GetDirectory()
        {
            var relativeDirectory = _options.ScanImageDirectory
                .Replace('/', Path.DirectorySeparatorChar)
                .TrimStart(Path.DirectorySeparatorChar);
            return Path.Combine(_environment.ContentRootPath, relativeDirectory);
        }
    }
}
