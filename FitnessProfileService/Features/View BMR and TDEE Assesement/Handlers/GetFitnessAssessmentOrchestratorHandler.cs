using FitnessProfileService.Common.Calculations;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Queries;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Handlers
{
    public class GetFitnessAssessmentOrchestratorHandler(IMediator mediator)
        : IRequestHandler<GetFitnessAssessmentOrchestrator, FitnessAssessmentResponse>
    {
        public async Task<FitnessAssessmentResponse> Handle(
            GetFitnessAssessmentOrchestrator request,
            CancellationToken cancellationToken)
        {
            var profile = await mediator.Send(
                new GetFitnessProfileForAssessmentQuery(request.UserId),
                cancellationToken);

            var measurement = await mediator.Send(
                new GetLatestBodyMeasurementForAssessmentQuery(request.UserId),
                cancellationToken);

            if (profile is null || measurement is null)
                return Unavailable("Fitness profile or body measurement is missing.");

            if (!Enum.IsDefined(profile.Gender) ||
                !Enum.IsDefined(profile.PhysicalActivityLevel))
                return Unavailable("Gender or physical activity level is unsupported.");

            if (measurement.WeightKg <= 0 || measurement.HeightCm <= 0)
                return Unavailable("Weight or height is invalid.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (profile.DateOfBirth == default || profile.DateOfBirth > today)
                return Unavailable("Date of birth is invalid.");

            var age = FitnessAssessmentCalculator.CalculateAge(
                profile.DateOfBirth,
                today);

            if (age < 18)
                return Unavailable("This assessment is only applicable to adults aged 18 or older.");

            var bmr = FitnessAssessmentCalculator.CalculateBmr(
                measurement.WeightKg,
                measurement.HeightCm,
                age,
                profile.Gender);

            if (bmr <= 0)
                return Unavailable("The supplied inputs do not yield a positive BMR estimate.");

            var tdee = FitnessAssessmentCalculator.CalculateTdee(
                bmr,
                profile.PhysicalActivityLevel);

            return new FitnessAssessmentResponse
            {
                IsAvailable = true,
                Age = age,
                BmrCaloriesPerDay = bmr,
                TdeeCaloriesPerDay = tdee
            };
        }

        private static FitnessAssessmentResponse Unavailable(string reason)
        {
            return new FitnessAssessmentResponse
            {
                IsAvailable = false,
                BmrCaloriesPerDay = null,
                TdeeCaloriesPerDay = null,
                UnavailableReason = reason
            };
        }
    }
}
