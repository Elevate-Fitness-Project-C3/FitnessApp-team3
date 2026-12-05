using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Quieres;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Handlers
{
    public class GetBodyAssessmentMeasurementsQueryHandler(
        IGeneralRepository<BodyMeasurement> repository)
        : IRequestHandler<GetBodyAssessmentMeasurementsQuery, BodyAssessmentMeasurementsDto>
    {
        public async Task<BodyAssessmentMeasurementsDto> Handle(
            GetBodyAssessmentMeasurementsQuery request,
            CancellationToken cancellationToken)
        {
            var measurements = repository.GetAll()
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId && x.FitnessProfile.IsOnboardingCompleted);

            var latestHeight = await measurements
                .Where(x => x.HeightCm > 0)
                .OrderByDescending(x => x.RecordedAt)
                .ThenByDescending(x => x.Id)
                .Select(x => (decimal?)x.HeightCm)
                .FirstOrDefaultAsync(cancellationToken);

            var latestWeights = await measurements
                .Where(x => x.WeightKg > 0)
                .OrderByDescending(x => x.RecordedAt)
                .ThenByDescending(x => x.Id)
                .Select(x => x.WeightKg)
                .Take(2)
                .ToListAsync(cancellationToken);

            return new BodyAssessmentMeasurementsDto
            {
                LatestHeightCm = latestHeight,

                LatestWeightKg = latestWeights.Count > 0
                    ? latestWeights[0]
                    : null,

                PreviousWeightKg = latestWeights.Count > 1
                    ? latestWeights[1]
                    : null
            };
        }
    }
}
