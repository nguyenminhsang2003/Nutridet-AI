using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;
using System.Linq;

namespace nutridet_ai_api.Repositories
{
    public class ScanImageRepository : IScanImageRepository
    {
        private readonly NutridetAiDbContext _context;
        private readonly IOutputNutritionRepository _outputNutritionRepository;
        private readonly IClock _clock;

        public ScanImageRepository(
            NutridetAiDbContext context,
            IOutputNutritionRepository outputNutritionRepository,
            IClock clock)
        {
            _context = context;
            _outputNutritionRepository = outputNutritionRepository;
            _clock = clock;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<ScanImage> CreateProcessingScanAsync(string imageUrl, int userId)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                throw new ArgumentException("imageUrl is required.", nameof(imageUrl));
            }

            var scanImage = new ScanImage
            {
                UserId = userId,
                ImageUrl = imageUrl,
                Status = ScanStatuses.Processing,
                CreatedAt = _clock.Now,
                IsDelete = false
            };

            _context.ScanImages.Add(scanImage);
            await _context.SaveChangesAsync();
            return scanImage;
        }

        public async Task UpdateAiExtractionAsync(
            int scanImageId,
            string rawResponse,
            string parsedNutritionJson,
            string provider,
            string model,
            string promptVersion,
            decimal? confidence,
            string confidenceStatus,
            string assumptionsJson,
            string missingFieldsJson)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(x => x.ScanImageId == scanImageId);
            if (scan == null)
            {
                throw new KeyNotFoundException("Scan was not found.");
            }

            ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.Extracted);
            scan.RawTextResponse = rawResponse;
            scan.ParsedNutritionJson = parsedNutritionJson;
            scan.AiProvider = provider;
            scan.AiModel = model;
            scan.PromptVersion = promptVersion;
            scan.AiConfidence = confidence;
            scan.ConfidenceStatus = confidenceStatus;
            scan.AssumptionsJson = assumptionsJson;
            scan.MissingFieldsJson = missingFieldsJson;
            scan.Status = ScanStatuses.Extracted;
            await _context.SaveChangesAsync();
        }

        public async Task<ScanImage?> GetForNutritionConfirmationAsync(int scanImageId, int userId)
        {
            return await _context.ScanImages
                .Include(s => s.OutputNutrition)
                .FirstOrDefaultAsync(s =>
                    s.ScanImageId == scanImageId &&
                    s.UserId == userId &&
                    !s.IsDelete);
        }

        public async Task<ScanImage?> GetForRetryAsync(int scanImageId, int userId)
        {
            return await _context.ScanImages
                .FirstOrDefaultAsync(s =>
                    s.ScanImageId == scanImageId &&
                    s.UserId == userId &&
                    !s.IsDelete);
        }

        public async Task MarkRetryingAsync(int scanImageId, int userId)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(s =>
                s.ScanImageId == scanImageId &&
                s.UserId == userId &&
                !s.IsDelete);

            if (scan == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            ScanStateMachine.EnsureCanRetry(scan.Status);
            ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.Processing);
            scan.Status = ScanStatuses.Processing;
            scan.FailureReason = null;
            scan.CompletedAt = null;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateParsedNutritionAsync(
            int scanImageId,
            int userId,
            string parsedNutritionJson,
            string? confidenceStatus = "user_confirmed",
            string? assumptionsJson = null)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(s =>
                s.ScanImageId == scanImageId &&
                s.UserId == userId &&
                !s.IsDelete);

            if (scan == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            if (scan.Status != ScanStatuses.Extracted && scan.Status != ScanStatuses.NeedsConfirmation)
            {
                throw new DomainException(
                    "Nutrition can only be updated while the scan is being processed or awaiting confirmation.",
                    "scan_state_invalid");
            }

            scan.ParsedNutritionJson = parsedNutritionJson;
            scan.ConfidenceStatus = confidenceStatus;
            scan.MissingFieldsJson = "[]";
            scan.AssumptionsJson = assumptionsJson ?? "[\"Nutrition values confirmed or edited by user.\"]";
            scan.FailureReason = null;
            await _context.SaveChangesAsync();
        }

        public async Task MarkRejectedAsync(int scanImageId, int userId)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(s =>
                s.ScanImageId == scanImageId &&
                s.UserId == userId &&
                !s.IsDelete);

            if (scan == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.Rejected);
            scan.Status = ScanStatuses.Rejected;
            scan.CompletedAt = null;
            await _context.SaveChangesAsync();
        }

        public async Task MarkCompletedAsync(int scanImageId)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(x => x.ScanImageId == scanImageId);
            if (scan == null)
            {
                throw new KeyNotFoundException("Scan was not found.");
            }

            ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.Completed);
            scan.Status = ScanStatuses.Completed;
            scan.CompletedAt = _clock.Now;
            scan.FailureReason = null;
            await _context.SaveChangesAsync();
        }

        public async Task MarkNeedsConfirmationAsync(int scanImageId)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(x => x.ScanImageId == scanImageId);
            if (scan == null)
            {
                throw new KeyNotFoundException("Scan was not found.");
            }

            ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.NeedsConfirmation);
            scan.Status = ScanStatuses.NeedsConfirmation;
            scan.CompletedAt = null;
            await _context.SaveChangesAsync();
        }

        public async Task MarkFailedAsync(int scanImageId, string failureReason)
        {
            var scan = await _context.ScanImages.FirstOrDefaultAsync(x => x.ScanImageId == scanImageId);
            if (scan == null)
            {
                return;
            }

            if (!string.Equals(scan.Status, ScanStatuses.Failed, StringComparison.Ordinal))
            {
                ScanStateMachine.EnsureCanTransition(scan.Status, ScanStatuses.Failed);
            }
            scan.Status = ScanStatuses.Failed;
            scan.FailureReason = failureReason.Length > 500 ? failureReason[..500] : failureReason;
            await _context.SaveChangesAsync();
        }

        public async Task<bool> SoftDeleteAsync(int scanImageId, int userId)
        {
            var scanImage = await _context.ScanImages
                .FirstOrDefaultAsync(s => s.ScanImageId == scanImageId && s.UserId == userId && !s.IsDelete);

            if (scanImage == null)
            {
                return false;
            }

            scanImage.IsDelete = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ScanImage?> GetInvokeAsync(int scanImageId, int userId)
        {
            return await _context.ScanImages
                .AsNoTracking()
                .Where(s => s.ScanImageId == scanImageId && s.UserId == userId && !s.IsDelete)
                .Include(s => s.OutputNutrition)
                    .ThenInclude(nutrition => nutrition!.OutputNutritionVisuals)
                .Include(s => s.OutputNutrition)
                    .ThenInclude(nutrition => nutrition!.OutputNutritionExcercises)
                .Select(s => new ScanImage
                {
                    ScanImageId = s.ScanImageId,
                    UserId = s.UserId,
                    ImageUrl = s.ImageUrl,
                    ParsedNutritionJson = s.ParsedNutritionJson,
                    AiProvider = s.AiProvider,
                    AiModel = s.AiModel,
                    PromptVersion = s.PromptVersion,
                    AiConfidence = s.AiConfidence,
                    ConfidenceStatus = s.ConfidenceStatus,
                    AssumptionsJson = s.AssumptionsJson,
                    MissingFieldsJson = s.MissingFieldsJson,
                    Status = s.Status,
                    FailureReason = s.FailureReason,
                    CreatedAt = s.CreatedAt,
                    CompletedAt = s.CompletedAt,
                    OutputNutrition = s.OutputNutrition == null ? null : new OutputNutrition
                    {
                        OutputNutritionId = s.OutputNutrition.OutputNutritionId,
                        ScanImageId = s.OutputNutrition.ScanImageId,
                        EnergyKcal = s.OutputNutrition.EnergyKcal,
                        CarbohydrateG = s.OutputNutrition.CarbohydrateG,
                        SugarG = s.OutputNutrition.SugarG,
                        ProteinG = s.OutputNutrition.ProteinG,
                        FatG = s.OutputNutrition.FatG,
                        SaturatedFatG = s.OutputNutrition.SaturatedFatG,
                        FiberG = s.OutputNutrition.FiberG,
                        SodiumMg = s.OutputNutrition.SodiumMg,
                        CholesterolMg = s.OutputNutrition.CholesterolMg,
                        OutputNutritionVisuals = s.OutputNutrition.OutputNutritionVisuals,
                        OutputNutritionExcercises = s.OutputNutrition.OutputNutritionExcercises
                    }
                })
                .FirstOrDefaultAsync();
        }

        public async Task<(List<ScanImage> Items, int TotalItems)> GetAllScanImagesByUserIdAsync(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            int page,
            int pageSize)
        {
            var query = _context.ScanImages.AsNoTracking().Where(s => s.UserId == userId && !s.IsDelete);
            if (startDate.HasValue)
            {
                query = query.Where(s => s.CreatedAt >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                var endExclusive = endDate.Value.Date.AddDays(1);
                query = query.Where(s => s.CreatedAt < endExclusive);
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new ScanImage
                {
                    ScanImageId = s.ScanImageId,
                    ImageUrl = s.ImageUrl,
                    ParsedNutritionJson = s.ParsedNutritionJson,
                    AiProvider = s.AiProvider,
                    AiModel = s.AiModel,
                    PromptVersion = s.PromptVersion,
                    AiConfidence = s.AiConfidence,
                    ConfidenceStatus = s.ConfidenceStatus,
                    AssumptionsJson = s.AssumptionsJson,
                    MissingFieldsJson = s.MissingFieldsJson,
                    Status = s.Status,
                    FailureReason = s.FailureReason,
                    CreatedAt = s.CreatedAt,
                    OutputNutrition = s.OutputNutrition == null ? null : new OutputNutrition
                    {
                        OutputNutritionId = s.OutputNutrition.OutputNutritionId,
                        ScanImageId = s.OutputNutrition.ScanImageId,
                        EnergyKcal = s.OutputNutrition.EnergyKcal,
                        SugarG = s.OutputNutrition.SugarG,
                        OutputNutritionVisuals = s.OutputNutrition.OutputNutritionVisuals,
                        OutputNutritionExcercises = s.OutputNutrition.OutputNutritionExcercises
                    }
                })
                .ToListAsync();

            return (items, totalItems);
        }
    }
}
