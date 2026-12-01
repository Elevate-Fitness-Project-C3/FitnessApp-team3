using System.Net;
using System.Text.Json;
using MediatR;
using NutritionService.Features.CalorieTarget.DTOs;
using NutritionService.Features.CalorieTarget.Enums;
using NutritionService.Features.CalorieTarget.Queries;

namespace NutritionService.Features.CalorieTarget.Handlers
{
    public class GetUserTdeeQueryHandler
        : IRequestHandler<
            GetUserTdeeQuery,
            FitnessProfileTdeeDto>
    {
        public const string ClientName = "FitnessProfile";

        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<GetUserTdeeQueryHandler>_logger;
        public GetUserTdeeQueryHandler(
            IHttpClientFactory httpFactory,
            ILogger<GetUserTdeeQueryHandler> logger)
        {
            _httpFactory = httpFactory;
            _logger = logger;
        }

        public async Task<FitnessProfileTdeeDto> Handle(
            GetUserTdeeQuery request,
            CancellationToken ct)
        {
            try
            {
                var client = _httpFactory
                    .CreateClient(ClientName);

                using var response = await client.GetAsync(
                    "api/fitness-profiles/me/tdee",ct);

                if (response.StatusCode
                    is HttpStatusCode.NotFound
                    or HttpStatusCode.UnprocessableEntity)
                {
                    return new FitnessProfileTdeeDto(
                        FitnessProfileTdeeStatus
                            .ProfileIncomplete,
                        Tdee: null,
                        ErrorMessage:
                            "User fitness profile is " +
                            "incomplete or missing.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "FitnessProfileService returned " +
                        "status code {StatusCode}.",
                        (int)response.StatusCode);

                    return new FitnessProfileTdeeDto(
                        FitnessProfileTdeeStatus
                            .ServiceUnavailable,
                        Tdee: null,
                        ErrorMessage:
                            "Fitness profile service is " +
                            "currently unavailable.");
                }

                var payload = await response.Content
                    .ReadFromJsonAsync<TdeeResponseDto>(ct);

                if (payload?.Tdee is null or <= 0)
                {
                    _logger.LogWarning(
                        "FitnessProfileService returned " +
                        "missing or invalid TDEE payload.");

                    return new FitnessProfileTdeeDto(
                        FitnessProfileTdeeStatus
                            .ProfileIncomplete,
                        Tdee: null,
                        ErrorMessage:
                            "TDEE value is missing or " +
                            "invalid in fitness profile.");
                }

                return new FitnessProfileTdeeDto(
                    FitnessProfileTdeeStatus.Available,
                    Tdee: payload.Tdee.Value,
                    CalculatedAt: payload.CalculatedAt);
            }
            catch (Exception ex) when (
                (ex is HttpRequestException
                    or JsonException
                    or TaskCanceledException)
                && !ct.IsCancellationRequested)
            {
                _logger.LogError(
                    ex,
                    "Failed to retrieve TDEE from " +
                    "FitnessProfileService.");

                return new FitnessProfileTdeeDto(
                    FitnessProfileTdeeStatus
                        .ServiceUnavailable,
                    Tdee: null,
                    ErrorMessage:
                        "Unable to reach " +
                        "FitnessProfileService.");
            }
        }

        private sealed record TdeeResponseDto(
            decimal? Tdee,
            DateTime? CalculatedAt);
    }
}