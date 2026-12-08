using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Handlers
{
    public class GetCompletedFitnessProfileQueryHandler(
        IGeneralRepository<FitnessProfile> repository)
        : IRequestHandler<GetCompletedFitnessProfileQuery, bool>
    {
        public async Task<bool> Handle(
            GetCompletedFitnessProfileQuery request,
            CancellationToken cancellationToken)
        {
            return await repository.GetAll()
                .AnyAsync(
                    x => x.UserId == request.UserId &&
                         x.IsOnboardingCompleted,
                    cancellationToken);
        }
    }
}
