using MediatR;
using TrainingService.Dtos.Exercises;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;

namespace TrainingService.Features.TrainingPrograms.GetPublishedTrainingPrograms {
    public record GetPublishedTrainingProgramsQuery(GetTrainingProgramRequestDto RequestDto) : IRequest<RequestResponse<PaginatedResult<GetTrainingProgramDto>>>;
}
