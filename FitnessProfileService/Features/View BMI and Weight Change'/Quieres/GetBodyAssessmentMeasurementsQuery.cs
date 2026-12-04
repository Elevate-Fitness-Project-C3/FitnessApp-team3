using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos;
using MediatR;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Quieres
{
    public record GetBodyAssessmentMeasurementsQuery(Guid UserId)
        : IRequest<BodyAssessmentMeasurementsDto>;

}
