using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;

namespace TrainingService.Features.TrainingPrograms.BrowsePublishedPrograms {
    public record BrowsePublishedProgramsQuery(RequestPaginatedDto RequestDto) : IRequest<RequestResponse<PaginatedResult<GetTrainingProgramDto>>>;
}
