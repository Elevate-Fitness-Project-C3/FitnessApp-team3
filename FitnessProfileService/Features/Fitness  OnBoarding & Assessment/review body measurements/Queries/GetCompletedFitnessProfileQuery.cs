using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries
{
    public record GetCompletedFitnessProfileQuery(Guid UserId)
        : IRequest<bool>;
}
