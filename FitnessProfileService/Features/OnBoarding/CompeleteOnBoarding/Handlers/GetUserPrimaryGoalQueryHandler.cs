using FitnessProfileService.Common.Enums;
using FitnessProfileService.Common.Middleware;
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
            var goal = await repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId)
                .Select(x => (PrimaryGoal?)x.PrimaryGoal)
                .FirstOrDefaultAsync(cancellationToken);

            if (goal is null)
                throw new NotFoundException(
                    "Fitness profile not found.");

            return goal.Value;
        }
    }
}