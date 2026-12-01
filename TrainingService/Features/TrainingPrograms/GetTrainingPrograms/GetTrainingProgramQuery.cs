using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;

namespace TrainingService.Features.TrainingPrograms.GetTrainingPrograms {
    public record GetTrainingProgramQuery(RequestPaginatedDto requestDto) : IRequest<RequestResponse<PaginatedResult<GetTrainingProgramDto>>>;


}