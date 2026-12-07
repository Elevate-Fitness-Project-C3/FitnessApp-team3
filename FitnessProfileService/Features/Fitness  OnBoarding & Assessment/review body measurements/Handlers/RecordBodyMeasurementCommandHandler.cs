using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Handlers
{
    public class RecordBodyMeasurementCommandHandler(
        IGeneralRepository<BodyMeasurement> repository)
        : IRequestHandler<RecordBodyMeasurementCommand, Unit>
    {
        public async Task<Unit> Handle(
            RecordBodyMeasurementCommand request,
            CancellationToken cancellationToken)
        {
            var measurement = new BodyMeasurement
            {
                UserId = request.UserId,
                HeightCm = request.HeightCm,
                WeightKg = request.WeightKg,
                RecordedAt = DateTime.UtcNow
            };

            repository.Add(measurement);

            await repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
