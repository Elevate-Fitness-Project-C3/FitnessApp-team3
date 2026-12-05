using FitnessProfileService.Common.Calculations;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Orchestrators;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Quieres;
using MediatR;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Handlers
{
    public class GetBodyAssessmentOrchestratorHandler(IMediator mediator)
        : IRequestHandler<GetBodyAssessmentOrchestrator, BodyAssessmentDto>
    {
        public async Task<BodyAssessmentDto> Handle(
            GetBodyAssessmentOrchestrator request,
            CancellationToken cancellationToken)
        {
            var measurements = await mediator.Send(
                new GetBodyAssessmentMeasurementsQuery
                (
                     request.UserId
                ),
                cancellationToken);

            var bmi = BmiCalculator.Calculate(
                measurements.LatestWeightKg,
                measurements.LatestHeightCm);

            var weightChange = WeightChangeCalculator.Calculate(
                measurements.LatestWeightKg,
                measurements.PreviousWeightKg);

            return new BodyAssessmentDto
            {
                Bmi = bmi,
                BmiStatus = BmiCalculator.GetBmiStatus(bmi),
                BmiUnit = "kg/m²",

                WeightChangeKg = weightChange,
                WeightChangeStatus = WeightChangeCalculator.GetStatus(weightChange),
                WeightUnit = "kg"
            };
        }
    }
}
