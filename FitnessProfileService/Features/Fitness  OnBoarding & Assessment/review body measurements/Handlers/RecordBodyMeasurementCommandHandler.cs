using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Common.Middleware;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Handlers
{
    public class RecordBodyMeasurementCommandHandler(
        IGeneralRepository<BodyMeasurement> repository,
        IGeneralRepository<FitnessProfile> profileRepository)
        : IRequestHandler<RecordBodyMeasurementCommand, Unit>
    {
        public async Task<Unit> Handle(
            RecordBodyMeasurementCommand request,
            CancellationToken cancellationToken)
        {
            var isEligible = await profileRepository.GetAll()
                .AnyAsync(
                    x => x.UserId == request.UserId &&
                         x.IsOnboardingCompleted,
                    cancellationToken);

            if (!isEligible)
                throw new NotFoundException(
                    "Completed fitness profile not found.");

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