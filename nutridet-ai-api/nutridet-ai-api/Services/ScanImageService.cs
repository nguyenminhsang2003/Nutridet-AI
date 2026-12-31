using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class ScanImageService : IScanImageService
    {
        private readonly IGeminiService _geminiService;
        private readonly IScanImageRepository _scanImageRepository;
        private readonly IOutputNutritionRepository _outputNutritionRepository;
        private readonly IOutputNutritionVisualService _outputNutritionVisualService;
        private readonly IOutputNutritionExcerciseService _outputNutritionExcerciseService;
        private readonly IDebtEngineService _debtEngineService;
        private readonly IDebtResultRepository _debtResultRepository;
        private readonly IUserReponsitory _userReponsitory;
        private readonly IScanImageStorageService _scanImageStorageService;
        private readonly IClock _clock;

        public ScanImageService(
            IGeminiService geminiService,
            IScanImageRepository scanImageRepository,
            IOutputNutritionRepository outputNutritionRepository,
            IOutputNutritionVisualService outputNutritionVisualService,
            IOutputNutritionExcerciseService outputNutritionExcerciseService,
            IDebtEngineService debtEngineService,
            IDebtResultRepository debtResultRepository,
            IUserReponsitory userReponsitory,
            IScanImageStorageService scanImageStorageService,
            IClock clock)
        {
            _geminiService = geminiService;
            _scanImageRepository = scanImageRepository;
            _outputNutritionRepository = outputNutritionRepository;
            _outputNutritionVisualService = outputNutritionVisualService;
            _outputNutritionExcerciseService = outputNutritionExcerciseService;
            _debtEngineService = debtEngineService;
            _debtResultRepository = debtResultRepository;
            _userReponsitory = userReponsitory;
            _scanImageStorageService = scanImageStorageService;
            _clock = clock;
        }

        public async Task<PagedScanHistoryDto> GetAllInvokeAsync(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            int? page,
            int? pageSize)
        {
            var userExists = await _userReponsitory.GetUserByIdAsync(userId);
            if (userExists == null)
            {
                throw new KeyNotFoundException("User was not found.");
            }

            var currentPage = Math.Max(page.GetValueOrDefault(1), 1);
            var currentPageSize = Math.Clamp(pageSize.GetValueOrDefault(10), 1, 100);
            var (items, totalItems) = await _scanImageRepository.GetAllScanImagesByUserIdAsync(
                userId, startDate, endDate, currentPage, currentPageSize);

            return new PagedScanHistoryDto
            {
                Page = currentPage,
                PageSize = currentPageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)currentPageSize),
                Items = items.Select(scan => new ScanHistoryItemDto
                {
                    ScanImageId = scan.ScanImageId,
                    ImageUrl = scan.ImageUrl,
                    CreatedAt = VietnamDateTimeMapper.ToOffset(scan.CreatedAt, _clock),
                    Status = scan.Status,
                    AiProvider = scan.AiProvider,
                    AiModel = scan.AiModel,
                    PromptVersion = scan.PromptVersion,
                    AiConfidence = scan.AiConfidence,
                    ConfidenceStatus = scan.ConfidenceStatus,
                    FailureReason = ScanMetadataParser.ToProcessingStatus(scan).FailureReason,
                    OutputNutritionId = scan.OutputNutrition?.OutputNutritionId,
                    Nutrition = scan.OutputNutrition == null ? null : NutritionDtoMapper.FromScan(scan),
                    Visuals = scan.OutputNutrition?.OutputNutritionVisuals.Select(item => new OutputNutritionVisualDto
                    {
                        Nutrient = item.Nutrient,
                        OriginalValue = item.OriginalValue,
                        VisualName = item.VisualName,
                        VisualAmount = item.VisualValue
                    }).ToList() ?? new(),
                    Exercises = scan.OutputNutrition?.OutputNutritionExcercises.Select(item => new OutputNutritionExcerciseDto
                    {
                        Id = item.Id,
                        Nutrient = item.Nutrient,
                        OriginalValue = item.OriginalValue,
                        Excercise = item.Excercise,
                        ExcerciseValue = item.ExcerciseValue,
                        Unit = item.Unit,
                        IsDone = item.IsDone
                    }).ToList() ?? new()
                }).ToList()
            };
        }

        public async Task<HealthInvoiceDetailDto?> GetInvokeAsync(int scanImageId, int userId)
        {
            var scan = await _scanImageRepository.GetInvokeAsync(scanImageId, userId);
            if (scan == null)
            {
                return null;
            }

            OutputNutritionDto? nutrition = null;
            DebtResult? savedDebt = null;
            var visuals = new List<OutputNutritionVisualDto>();
            var exercises = new List<OutputNutritionExcerciseDto>();

            if (scan.OutputNutrition != null)
            {
                nutrition = NutritionDtoMapper.FromScan(scan);
                savedDebt = await _debtResultRepository.GetByOutputNutritionIdAsync(
                    scan.OutputNutrition.OutputNutritionId, userId);

                visuals = scan.OutputNutrition.OutputNutritionVisuals.Select(item => new OutputNutritionVisualDto
                {
                    Nutrient = item.Nutrient,
                    OriginalValue = item.OriginalValue,
                    VisualName = item.VisualName,
                    VisualAmount = item.VisualValue
                }).ToList();

                exercises = scan.OutputNutrition.OutputNutritionExcercises.Select(item => new OutputNutritionExcerciseDto
                {
                    Id = item.Id,
                    Nutrient = item.Nutrient,
                    OriginalValue = item.OriginalValue,
                    Excercise = item.Excercise,
                    ExcerciseValue = item.ExcerciseValue,
                    Unit = item.Unit,
                    IsDone = item.IsDone
                }).ToList();
            }

            return new HealthInvoiceDetailDto
            {
                ScanImageId = scan.ScanImageId,
                CreatedAt = VietnamDateTimeMapper.ToOffset(scan.CreatedAt, _clock),
                ImageUrl = scan.ImageUrl,
                Status = scan.Status,
                Processing = ScanMetadataParser.ToProcessingStatus(scan),
                AiProvider = scan.AiProvider,
                AiModel = scan.AiModel,
                PromptVersion = scan.PromptVersion,
                AiConfidence = scan.AiConfidence,
                ConfidenceStatus = scan.ConfidenceStatus,
                AssumptionsJson = scan.AssumptionsJson,
                MissingFieldsJson = scan.MissingFieldsJson,
                FailureReason = ScanMetadataParser.ToProcessingStatus(scan).FailureReason,
                Nutrition = nutrition,
                Debt = savedDebt == null ? null : new DebtEngineResultDto
                {
                    RuleVersion = savedDebt.RuleVersion,
                    SugarCubes = savedDebt.SugarCubes,
                    WorkoutMinutes = savedDebt.WorkoutMinutes,
                    HealthDamageScore = savedDebt.HealthDamageScore,
                    FeedbackLevel = savedDebt.FeedbackLevel
                },
                Visuals = visuals,
                Exercises = exercises
            };
        }

        public async Task<HealthInvoiceDto> ConfirmNutritionAsync(
            int scanImageId,
            int userId,
            NutritionConfirmationRequest request)
        {
            if (scanImageId <= 0 || userId <= 0)
            {
                throw new ArgumentException("scanImageId and userId must be positive.");
            }

            ArgumentNullException.ThrowIfNull(request);
            var decision = request.Decision?.Trim().ToLowerInvariant();
            if (decision != "confirm" && decision != "reject")
            {
                throw new ArgumentException("Decision must be either 'confirm' or 'reject'.");
            }

            var scanImage = await _scanImageRepository.GetForNutritionConfirmationAsync(scanImageId, userId);
            if (scanImage == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            ScanStateMachine.EnsureCanConfirm(scanImage.Status);

            if (decision == "reject")
            {
                await _scanImageRepository.MarkRejectedAsync(scanImageId, userId);
                return new HealthInvoiceDto
                {
                    ScanImageId = scanImageId,
                    Status = ScanStatuses.Rejected,
                    Processing = new ScanProcessingStatusDto { Status = ScanStatuses.Rejected }
                };
            }

            if (scanImage.OutputNutrition != null)
            {
                throw new DomainException(
                    "This scan already has confirmed nutrition.",
                    "confirmation_duplicate");
            }

            if (request.Nutrition == null)
            {
                throw new ArgumentException("Nutrition is required when decision is 'confirm'.");
            }

            request.Nutrition.NormalizeBasis();
            if (request.Nutrition.basis == NutritionBasisValues.Unknown)
            {
                throw new ArgumentException("Nutrition basis is required when confirming nutrition.");
            }

            if (NutritionPortionCalculator.NeedsPortionConfirmation(request.Nutrition))
            {
                throw new ArgumentException(
                    "The consumed amount or serving count is required for this nutrition basis.");
            }

            var confirmedNutrition = NutritionPortionCalculator.ToConsumedPortion(request.Nutrition);
            NutritionCoreFieldsValidator.EnsureDebtEngineInputs(confirmedNutrition);
            confirmedNutrition.Validate();
            var confirmationAssumption = NutritionPortionCalculator.GetConversionAssumption(
                request.Nutrition, confirmedNutrition);
            var parsedNutritionJson = System.Text.Json.JsonSerializer.Serialize(confirmedNutrition);
            var assumptionsJson = confirmationAssumption == null
                ? "[\"Nutrition values confirmed or edited by user.\"]"
                : System.Text.Json.JsonSerializer.Serialize(new[]
                {
                    "Nutrition values confirmed or edited by user.",
                    confirmationAssumption
                });

            try
            {
                await using var transaction = await _scanImageRepository.BeginTransactionAsync();
                try
                {
                    await _scanImageRepository.UpdateParsedNutritionAsync(
                        scanImageId, userId, parsedNutritionJson, "user_confirmed", assumptionsJson);

                    var outputNutrition = await _outputNutritionRepository.SaveOrUpdateOutputNutritionAsync(
                        scanImageId, userId, parsedNutritionJson);
                    var visuals = await _outputNutritionVisualService.ConvertNutritionAsync(
                        outputNutrition.OutputNutritionId, confirmedNutrition);
                    var exercises = await _outputNutritionExcerciseService.CreateExercisesAsync(
                        scanImageId, outputNutrition.OutputNutritionId, userId);
                    var debt = await _debtEngineService.CalculateAsync(confirmedNutrition);
                    await _debtResultRepository.SaveAsync(new DebtResult
                    {
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        RuleVersion = debt.RuleVersion,
                        SugarCubes = debt.SugarCubes,
                        WorkoutMinutes = debt.WorkoutMinutes,
                        HealthDamageScore = debt.HealthDamageScore,
                        FeedbackLevel = debt.FeedbackLevel,
                        CreatedAt = _clock.Now
                    });

                    await _scanImageRepository.MarkCompletedAsync(scanImageId);
                    await transaction.CommitAsync();

                    return new HealthInvoiceDto
                    {
                        ScanImageId = scanImageId,
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        Status = ScanStatuses.Completed,
                        Processing = new ScanProcessingStatusDto
                        {
                            Status = ScanStatuses.Completed,
                            ConfidenceStatus = "user_confirmed"
                        },
                        Nutrition = confirmedNutrition,
                        Visuals = visuals,
                        Exercises = exercises,
                        Debt = debt
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                await _scanImageRepository.MarkFailedAsync(
                    scanImageId,
                    ScanFailureReason.ToClientMessage(ex));
                throw;
            }
        }

        public async Task<HealthInvoiceDto> ScanImageAsync(
            string imageBase64,
            int userId,
            CancellationToken cancellationToken = default,
            string? imageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(imageBase64))
            {
                throw new ArgumentException("Image data is required.");
            }

            var scanImage = await _scanImageRepository.CreateProcessingScanAsync(
                imageUrl ?? throw new ArgumentException("imageUrl is required.", nameof(imageUrl)),
                userId);

            return await ProcessScanAsync(scanImage, imageBase64, userId, cancellationToken);
        }

        public async Task<HealthInvoiceDto> RetryFailedScanAsync(
            int scanImageId,
            int userId,
            CancellationToken cancellationToken = default)
        {
            var scanImage = await _scanImageRepository.GetForRetryAsync(scanImageId, userId);
            if (scanImage == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            ScanStateMachine.EnsureCanRetry(scanImage.Status);
            if (string.IsNullOrWhiteSpace(scanImage.ImageUrl))
            {
                throw new DomainException("This scan has no stored image to retry.", "retry_unavailable");
            }

            byte[] imageBytes;
            try
            {
                imageBytes = await _scanImageStorageService.ReadAsync(scanImage.ImageUrl, cancellationToken);
            }
            catch (FileNotFoundException)
            {
                throw new DomainException("The stored image is unavailable for retry.", "retry_unavailable");
            }

            var contentType = GetContentType(scanImage.ImageUrl);
            await _scanImageRepository.MarkRetryingAsync(scanImageId, userId);
            var imageDataUrl = $"data:{contentType};base64,{Convert.ToBase64String(imageBytes)}";
            return await ProcessScanAsync(scanImage, imageDataUrl, userId, cancellationToken);
        }

        private async Task<HealthInvoiceDto> ProcessScanAsync(
            ScanImage scanImage,
            string imageBase64,
            int userId,
            CancellationToken cancellationToken)
        {
            try
            {
                var aiExtraction = await _geminiService.GenerateAsync(imageBase64, cancellationToken);
                aiExtraction.Nutrition.NormalizeBasis();
                aiExtraction.Nutrition.Validate();

                var needsPortionConfirmation = NutritionPortionCalculator.NeedsPortionConfirmation(
                    aiExtraction.Nutrition);
                var consumedNutrition = needsPortionConfirmation
                    ? aiExtraction.Nutrition
                    : NutritionPortionCalculator.ToConsumedPortion(aiExtraction.Nutrition);
                var conversionAssumption = needsPortionConfirmation
                    ? null
                    : NutritionPortionCalculator.GetConversionAssumption(
                        aiExtraction.Nutrition, consumedNutrition);
                if (conversionAssumption != null)
                {
                    aiExtraction.Assumptions.Add(conversionAssumption);
                }

                var missingFields = aiExtraction.MissingFields
                    .Concat(NutritionCoreFieldsValidator.HasDebtEngineInputs(consumedNutrition)
                        ? Array.Empty<string>()
                        : ScanRequiredFields.CoreNutritionFields.Where(field =>
                            field == "energyKcal" && consumedNutrition.energyKcal is null ||
                            field == "sugarG" && consumedNutrition.sugarG is null))
                    .Concat(needsPortionConfirmation
                        ? new[] { "portionBasis" }
                        : Array.Empty<string>())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var parsedNutritionJson = System.Text.Json.JsonSerializer.Serialize(aiExtraction.Nutrition);
                var assumptionsJson = System.Text.Json.JsonSerializer.Serialize(aiExtraction.Assumptions);
                var missingFieldsJson = System.Text.Json.JsonSerializer.Serialize(missingFields);

                await _scanImageRepository.UpdateAiExtractionAsync(
                    scanImage.ScanImageId,
                    aiExtraction.RawResponse,
                    parsedNutritionJson,
                    aiExtraction.Provider,
                    aiExtraction.Model,
                    aiExtraction.PromptVersion,
                    aiExtraction.Confidence,
                    aiExtraction.ConfidenceStatus,
                    assumptionsJson,
                    missingFieldsJson);

                if (missingFields.Count > 0)
                {
                    await _scanImageRepository.MarkNeedsConfirmationAsync(scanImage.ScanImageId);
                    return new HealthInvoiceDto
                    {
                        ScanImageId = scanImage.ScanImageId,
                        Status = ScanStatuses.NeedsConfirmation,
                        Processing = new ScanProcessingStatusDto
                        {
                            Status = ScanStatuses.NeedsConfirmation,
                            ConfidenceStatus = aiExtraction.ConfidenceStatus,
                            MissingFields = missingFields,
                            Assumptions = aiExtraction.Assumptions
                        },
                        Nutrition = aiExtraction.Nutrition
                    };
                }

                await using var transaction = await _scanImageRepository.BeginTransactionAsync();
                try
                {
                    NutritionCoreFieldsValidator.EnsureDebtEngineInputs(consumedNutrition);
                    var nutritionJsonForStorage = System.Text.Json.JsonSerializer.Serialize(consumedNutrition);
                    var outputNutrition = await _outputNutritionRepository.SaveOrUpdateOutputNutritionAsync(
                        scanImage.ScanImageId, userId, nutritionJsonForStorage);
                    await _scanImageRepository.UpdateParsedNutritionAsync(
                        scanImage.ScanImageId,
                        userId,
                        nutritionJsonForStorage,
                        aiExtraction.ConfidenceStatus,
                        assumptionsJson);

                    var visuals = await _outputNutritionVisualService.ConvertNutritionAsync(
                        outputNutrition.OutputNutritionId, consumedNutrition);
                    var exercises = await _outputNutritionExcerciseService.CreateExercisesAsync(
                        scanImage.ScanImageId, outputNutrition.OutputNutritionId, userId);
                    var debt = await _debtEngineService.CalculateAsync(consumedNutrition);
                    var existingDebt = await _debtResultRepository.GetByOutputNutritionIdAsync(
                        outputNutrition.OutputNutritionId, userId);
                    if (existingDebt == null)
                    {
                        await _debtResultRepository.SaveAsync(new DebtResult
                        {
                            OutputNutritionId = outputNutrition.OutputNutritionId,
                            RuleVersion = debt.RuleVersion,
                            SugarCubes = debt.SugarCubes,
                            WorkoutMinutes = debt.WorkoutMinutes,
                            HealthDamageScore = debt.HealthDamageScore,
                            FeedbackLevel = debt.FeedbackLevel,
                            CreatedAt = _clock.Now
                        });
                    }

                    await _scanImageRepository.MarkCompletedAsync(scanImage.ScanImageId);
                    await transaction.CommitAsync();

                    return new HealthInvoiceDto
                    {
                        ScanImageId = scanImage.ScanImageId,
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        Status = ScanStatuses.Completed,
                        Nutrition = consumedNutrition,
                        Visuals = visuals,
                        Exercises = exercises,
                        Debt = debt
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                await _scanImageRepository.MarkFailedAsync(
                    scanImage.ScanImageId,
                    ScanFailureReason.Canceled);
                throw;
            }
            catch (Exception ex)
            {
                await _scanImageRepository.MarkFailedAsync(
                    scanImage.ScanImageId,
                    ScanFailureReason.ToClientMessage(ex));
                throw;
            }
        }

        private static string GetContentType(string imageUrl)
        {
            return Path.GetExtension(imageUrl).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };
        }
    }
}
