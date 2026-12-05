using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators
{
    public record GetFitnessAssessmentOrchestrator(Guid UserId)
        : IRequest<FitnessAssessmentResponse>;
}
