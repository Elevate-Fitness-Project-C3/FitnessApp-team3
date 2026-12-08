using FitnessProfileService.Common.Middleware;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Dtos;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Handlers
{
    public class GetUserPrimaryGoalQueryHandler(
        IGeneralRepository<FitnessProfile> repository)
        : IRequestHandler<GetUserPrimaryGoalQuery, UserTrainingProfileDto>
    {
        public async Task<UserTrainingProfileDto> Handle(
            GetUserPrimaryGoalQuery request,
            CancellationToken cancellationToken)
        {
            var result = await repository.GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.UserId == request.UserId &&
                    x.IsOnboardingCompleted)
                .Select(x => new UserTrainingProfileDto
                {
                    UserId = x.UserId,
                    PrimaryGoal = x.PrimaryGoal,
                    AvailableDaysPerWeek = x.AvailableDaysPerWeek
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (result is null)
                throw new NotFoundException(
                    "Completed fitness profile not found.");

            return result;
        }
    }
}