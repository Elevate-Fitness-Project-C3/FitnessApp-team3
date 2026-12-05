using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Queries;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Handlers
{
    public class GetFitnessProfileForAssessmentQueryHandler(
        IGeneralRepository<FitnessProfile> repository)
        : IRequestHandler<GetFitnessProfileForAssessmentQuery, FitnessProfileAssessmentDto?>
    {
        public async Task<FitnessProfileAssessmentDto?> Handle(
            GetFitnessProfileForAssessmentQuery request,
            CancellationToken cancellationToken)
        {
            return await repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId && x.IsOnboardingCompleted)
                .ProjectToType<FitnessProfileAssessmentDto>()
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
