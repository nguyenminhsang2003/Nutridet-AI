using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories;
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

        public ScanImageService(IGeminiService geminiService, 
                                IScanImageRepository scanImageRepository, 
                                IOutputNutritionRepository outputNutritionRepository,
                                IOutputNutritionVisualService outputNutritionVisualService,
                                IOutputNutritionExcerciseService outputNutritionExcerciseService,
                                IDebtEngineService debtEngineService,
                                IDebtResultRepository debtResultRepository,
                                IUserReponsitory userReponsitory)
        {
            _geminiService = geminiService;
            _scanImageRepository = scanImageRepository;
            _outputNutritionRepository = outputNutritionRepository;
            _outputNutritionVisualService = outputNutritionVisualService;
            _outputNutritionExcerciseService = outputNutritionExcerciseService;
            _debtEngineService = debtEngineService;
            _debtResultRepository = debtResultRepository;
            _userReponsitory = userReponsitory;
        }

        public async Task<PagedScanHistoryDto> GetAllInvokeAsync(int userId, DateTime? startDate, DateTime? endDate, int? page, int? pageSize)
        {
            var userExit = await _userReponsitory.GetUserByIdAsync(userId);
            if (userExit == null)
            {
                throw new KeyNotFoundException("User was not found.");
            }

            var currentPage = page.GetValueOrDefault(1);
            var currentPageSize = pageSize.GetValueOrDefault(10);
            currentPage = Math.Max(currentPage, 1);
            currentPageSize = Math.Clamp(currentPageSize, 1, 100);

            var (items, totalItems) = await _scanImageRepository.GetAllScanImagesByUserIdAsync(
                userId,
                startDate,
                endDate,
                currentPage,
                currentPageSize);

            var totalPages = (int)Math.Ceiling(totalItems / (double)currentPageSize);

            return new PagedScanHistoryDto
            {
                Page = currentPage,
                PageSize = currentPageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items.Select(scan => new ScanHistoryItemDto
                {
                    ScanImageId = scan.ScanImageId,
                    ImageUrl = scan.ImageUrl,
                    CreatedAt = scan.CreatedAt,
                    Status = scan.Status,
                    AiProvider = scan.AiProvider,
                    AiModel = scan.AiModel,
                    PromptVersion = scan.PromptVersion,
                    AiConfidence = scan.AiConfidence,
                    ConfidenceStatus = scan.ConfidenceStatus,
                    FailureReason = scan.FailureReason,
                    OutputNutritionId = scan.OutputNutrition?.OutputNutritionId,
                    Nutrition = scan.OutputNutrition == null ? null : new OutputNutritionDto
                    {
                        energyKcal = scan.OutputNutrition.EnergyKcal,
                        sugarG = scan.OutputNutrition.SugarG
                    },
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
                nutrition = new OutputNutritionDto
                {
                    energyKcal = scan.OutputNutrition.EnergyKcal,
                    carbohydrateG = scan.OutputNutrition.CarbohydrateG,
                    sugarG = scan.OutputNutrition.SugarG,
                    proteinG = scan.OutputNutrition.ProteinG,
                    fatG = scan.OutputNutrition.FatG,
                    saturatedFatG = scan.OutputNutrition.SaturatedFatG,
                    fiberG = scan.OutputNutrition.FiberG,
                    sodiumMg = scan.OutputNutrition.SodiumMg,
                    cholesterolMg = scan.OutputNutrition.CholesterolMg
                };

                savedDebt = await _debtResultRepository.GetByOutputNutritionIdAsync(
                    scan.OutputNutrition.OutputNutritionId,
                    userId);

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
                CreatedAt = scan.CreatedAt,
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
                FailureReason = scan.FailureReason,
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

            if (scanImage.Status != ScanStatuses.NeedsConfirmation)
            {
                throw new InvalidOperationException("Only scans with needs_confirmation status can be confirmed or rejected.");
            }

            if (decision == "reject")
            {
                await _scanImageRepository.MarkRejectedAsync(scanImageId, userId);
                return new HealthInvoiceDto
                {
                    ScanImageId = scanImageId,
                    Status = ScanStatuses.Rejected,
                    Processing = new ScanProcessingStatusDto
                    {
                        Status = ScanStatuses.Rejected
                    }
                };
            }

            if (request.Nutrition == null)
            {
                throw new ArgumentException("Nutrition is required when decision is 'confirm'.");
            }

            request.Nutrition.Validate();
            var parsedNutritionJson = System.Text.Json.JsonSerializer.Serialize(request.Nutrition);

            try
            {
                await using var transaction = await _scanImageRepository.BeginTransactionAsync();
                try
                {
                    await _scanImageRepository.UpdateParsedNutritionAsync(
                        scanImageId,
                        userId,
                        parsedNutritionJson);

                    var outputNutrition = await _outputNutritionRepository.SaveOrUpdateOutputNutritionAsync(
                        scanImageId,
                        userId,
                        parsedNutritionJson);

                    var visuals = await _outputNutritionVisualService.ConvertNutritionAsync(
                        outputNutrition.OutputNutritionId,
                        request.Nutrition);
                    var exercises = await _outputNutritionExcerciseService.CreateExercisesAsync(
                        scanImageId,
                        outputNutrition.OutputNutritionId,
                        userId);
                    var debt = await _debtEngineService.CalculateAsync(request.Nutrition);
                    await _debtResultRepository.SaveAsync(new DebtResult
                    {
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        RuleVersion = debt.RuleVersion,
                        SugarCubes = debt.SugarCubes,
                        WorkoutMinutes = debt.WorkoutMinutes,
                        HealthDamageScore = debt.HealthDamageScore,
                        FeedbackLevel = debt.FeedbackLevel,
                        CreatedAt = DateTime.Now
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
                        Nutrition = request.Nutrition,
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
                await _scanImageRepository.MarkFailedAsync(scanImageId, ex.Message);
                throw;
            }
        }

        public async Task<HealthInvoiceDto> ScanImageAsync(string imageBase64, int userId)
        {
            if (string.IsNullOrWhiteSpace(imageBase64))
            {
                throw new ArgumentException("Image data is required.");
            }

            var scanImage = await _scanImageRepository.CreateProcessingScanAsync(imageBase64, userId);

            try
            {
                var aiExtraction = await _geminiService.GenerateAsync(imageBase64);
                var parsedNutritionJson = System.Text.Json.JsonSerializer.Serialize(aiExtraction.Nutrition);
                var assumptionsJson = System.Text.Json.JsonSerializer.Serialize(aiExtraction.Assumptions);
                var missingFieldsJson = System.Text.Json.JsonSerializer.Serialize(aiExtraction.MissingFields);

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

                if (ScanRequiredFields.NeedsConfirmation(aiExtraction.MissingFields))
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
                            MissingFields = aiExtraction.MissingFields,
                            Assumptions = aiExtraction.Assumptions
                        },
                        Nutrition = aiExtraction.Nutrition
                    };
                }

                await using var transaction = await _scanImageRepository.BeginTransactionAsync();
                try
                {
                    var outputNutrition = await _outputNutritionRepository.SaveOutputNutritionAsync(
                        scanImage.ScanImageId,
                        parsedNutritionJson);

                    var nutrition = aiExtraction.Nutrition;
                    var visuals = await _outputNutritionVisualService.ConvertNutritionAsync(
                        outputNutrition.OutputNutritionId,
                        nutrition);
                    var exercises = await _outputNutritionExcerciseService.CreateExercisesAsync(
                        scanImage.ScanImageId,
                        outputNutrition.OutputNutritionId,
                        userId);
                    var debt = await _debtEngineService.CalculateAsync(nutrition);
                    await _debtResultRepository.SaveAsync(new DebtResult
                    {
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        RuleVersion = debt.RuleVersion,
                        SugarCubes = debt.SugarCubes,
                        WorkoutMinutes = debt.WorkoutMinutes,
                        HealthDamageScore = debt.HealthDamageScore,
                        FeedbackLevel = debt.FeedbackLevel,
                        CreatedAt = DateTime.Now
                    });

                    await _scanImageRepository.MarkCompletedAsync(scanImage.ScanImageId);
                    await transaction.CommitAsync();

                    return new HealthInvoiceDto
                    {
                        ScanImageId = scanImage.ScanImageId,
                        OutputNutritionId = outputNutrition.OutputNutritionId,
                        Status = ScanStatuses.Completed,
                        Nutrition = nutrition,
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
                await _scanImageRepository.MarkFailedAsync(scanImage.ScanImageId, ex.Message);
                throw;
            }
        }
    }
}
