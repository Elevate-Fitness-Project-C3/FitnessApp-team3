using FitnessProfileService.Common.Enums;
using MediatR;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Queries
{
    public record GetUserPrimaryGoalQuery(Guid UserId)
        : IRequest<PrimaryGoal>;
}
