using FitnessProfileService.Common.Enums;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Handlers
{
    public class GetUserPrimaryGoalQueryHandler(
        IGeneralRepository<FitnessProfile> repository)
        : IRequestHandler<GetUserPrimaryGoalQuery, PrimaryGoal>
    {
        public async Task<PrimaryGoal> Handle(
            GetUserPrimaryGoalQuery request,
            CancellationToken cancellationToken)
        {
            var profile = await repository.GetAll()
                .Where(x => x.UserId == request.UserId)
                .Select(x => x.PrimaryGoal)
                .FirstOrDefaultAsync(cancellationToken);

            return profile;
        }
    }
}