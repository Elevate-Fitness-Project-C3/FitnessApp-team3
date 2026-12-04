using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos;
using MediatR;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Orchestrators
{
    public record GetBodyAssessmentOrchestrator(Guid UserId)
        : IRequest<BodyAssessmentDto>;
}
