using FitnessProfileService.Common.Enums;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Dtos;
using MediatR;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Queries
{
    public record GetUserPrimaryGoalQuery(Guid UserId)
        : IRequest<UserTrainingProfileDto>;
}
