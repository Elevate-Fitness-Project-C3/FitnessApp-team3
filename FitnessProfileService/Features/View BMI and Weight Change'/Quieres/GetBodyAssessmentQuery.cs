using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos;
using MediatR;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Quieres
{
    public class GetBodyAssessmentQuery : IRequest<BodyAssessmentDto>
    {
        public Guid UserId { get; set; }
    }
}
