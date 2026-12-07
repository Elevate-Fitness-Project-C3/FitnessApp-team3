using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command
{
    public record RecordBodyMeasurementCommand(
        Guid UserId,
        decimal HeightCm,
        decimal WeightKg
    ) : IRequest<Unit>;
}
