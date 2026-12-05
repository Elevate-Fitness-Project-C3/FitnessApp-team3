using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Queries;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Handlers
{
    public class GetLatestBodyMeasurementForAssessmentQueryHandler(
        IGeneralRepository<BodyMeasurement> repository)
        : IRequestHandler<GetLatestBodyMeasurementForAssessmentQuery, BodyMeasurementAssessmentDto?>
    {
        public async Task<BodyMeasurementAssessmentDto?> Handle(
            GetLatestBodyMeasurementForAssessmentQuery request,
            CancellationToken cancellationToken)
        {
            return await repository.GetAll()
                .Where(x => x.UserId == request.UserId)
                .OrderByDescending(x => x.RecordedAt)
                .ThenByDescending(x => x.Id)
                .ProjectToType<BodyMeasurementAssessmentDto>()
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
