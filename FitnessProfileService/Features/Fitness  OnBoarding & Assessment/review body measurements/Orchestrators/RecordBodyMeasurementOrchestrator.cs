using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Orchestrators
{
    public record RecordBodyMeasurementOrchestrator(
        Guid UserId,
        decimal HeightCm,
        decimal WeightKg) : IRequest<Unit>;
}
