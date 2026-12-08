using FitnessProfileService.Common.Middleware;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Orchestrators;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Handlers
{
    public class RecordBodyMeasurementOrchestratorHandler(IMediator mediator)
        : IRequestHandler<RecordBodyMeasurementOrchestrator, Unit>
    {
        public async Task<Unit> Handle(
            RecordBodyMeasurementOrchestrator request,
            CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.");

            var isEligible = await mediator.Send(
                new GetCompletedFitnessProfileQuery(request.UserId),
                cancellationToken);

            if (!isEligible)
                throw new NotFoundException(
                    "Completed fitness profile not found.");

            await mediator.Send(
                new RecordBodyMeasurementCommand(
                    request.UserId,
                    request.HeightCm,
                    request.WeightKg),
                cancellationToken);

            return Unit.Value;
        }
    }
}
