using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Dtos;
using FitnessProfileService.Features.Shared;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries
{
    public record GetBodyMeasurementsHistoryQuery(Guid UserId,
        int PageIndex = 1,
        int PageSize = 10)
        : IRequest<PaginatedResult<BodyMeasurementResponseDto>>;
}
