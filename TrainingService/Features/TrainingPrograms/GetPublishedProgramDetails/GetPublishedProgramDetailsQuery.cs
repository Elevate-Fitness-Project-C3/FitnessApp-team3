using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;

namespace TrainingService.Features.TrainingPrograms.GetPublishedProgramDetails {
    public record GetPublishedProgramDetailsQuery(Guid Id) : IRequest<RequestResponse<PublishedProgramDetailsDto>>;
}
