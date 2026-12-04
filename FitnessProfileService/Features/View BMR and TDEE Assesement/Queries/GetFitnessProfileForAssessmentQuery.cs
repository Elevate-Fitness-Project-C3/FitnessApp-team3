using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Queries
{
    public record GetFitnessProfileForAssessmentQuery(Guid UserId)
        : IRequest<FitnessProfileAssessmentDto?>;
}
