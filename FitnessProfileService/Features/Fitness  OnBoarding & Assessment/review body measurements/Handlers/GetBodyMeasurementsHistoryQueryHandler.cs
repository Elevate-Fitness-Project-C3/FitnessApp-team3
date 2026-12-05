using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Repositories;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Dtos;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries;
using FitnessProfileService.Features.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Handlers
{
    public class GetBodyMeasurementsHistoryQueryHandler(
        IGeneralRepository<BodyMeasurement> repository)
        : IRequestHandler<GetBodyMeasurementsHistoryQuery, PaginatedResult<BodyMeasurementResponseDto>>
    {
        public async Task<PaginatedResult<BodyMeasurementResponseDto>> Handle(
            GetBodyMeasurementsHistoryQuery request,
            CancellationToken cancellationToken)
        {
            var query = repository.GetAll().AsNoTracking()
                .Where(x => x.UserId == request.UserId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.RecordedAt)
                .ThenByDescending(x => x.Id)
                .Skip(checked((request.PageIndex - 1) * request.PageSize))
                .Take(request.PageSize)
                .Select(x => new BodyMeasurementResponseDto
                {
                    HeightCm = x.HeightCm,
                    WeightKg = x.WeightKg,
                    RecordedAt = x.RecordedAt
                })
                .ToListAsync(cancellationToken);

            return PaginatedResult<BodyMeasurementResponseDto>.Create(
                items,
                totalCount,
                request.PageIndex,
                request.PageSize);
        }
    }
}
