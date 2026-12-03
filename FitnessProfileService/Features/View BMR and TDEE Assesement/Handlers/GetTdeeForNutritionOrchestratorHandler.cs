using FitnessProfileService.Common.Calculations;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Queries;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Handlers
{
    public class GetTdeeForNutritionOrchestratorHandler(IMediator mediator)
        : IRequestHandler<GetTdeeForNutritionOrchestrator, NutritionTdeeResponse>
    {
        public async Task<NutritionTdeeResponse> Handle(
            GetTdeeForNutritionOrchestrator request,
            CancellationToken cancellationToken)
        {
            var profile = await mediator.Send(
                new GetFitnessProfileForAssessmentQuery(request.UserId),
                cancellationToken);

            var measurement = await mediator.Send(
                new GetLatestBodyMeasurementForAssessmentQuery(request.UserId),
                cancellationToken);

            if (profile is null || measurement is null)
                throw new KeyNotFoundException(
                    "Fitness profile or body measurement was not found.");

            if (!Enum.IsDefined(profile.Gender) ||
                !Enum.IsDefined(profile.PhysicalActivityLevel))
                throw new InvalidOperationException(
                    "Gender or physical activity level is unsupported.");

            if (measurement.WeightKg <= 0 || measurement.HeightCm <= 0)
                throw new InvalidOperationException(
                    "Weight or height is invalid.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var age = FitnessAssessmentCalculator.CalculateAge(
                profile.DateOfBirth,
                today);

            if (age < 18)
                throw new InvalidOperationException(
                    "TDEE assessment is only applicable to adults aged 18 or older.");

            var bmr = FitnessAssessmentCalculator.CalculateBmr(
                measurement.WeightKg,
                measurement.HeightCm,
                age,
                profile.Gender);

            var tdee = FitnessAssessmentCalculator.CalculateTdee(
                bmr,
                profile.PhysicalActivityLevel);

            return new NutritionTdeeResponse
            {
                UserId = request.UserId,
                TdeeCaloriesPerDay = tdee,
                CalculatedAt = DateTime.UtcNow
            };
        }
    }
}
