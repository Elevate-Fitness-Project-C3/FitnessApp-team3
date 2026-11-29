using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;

namespace TrainingService.Features.TrainingPrograms.CheckProgramPublishReadiness {
    public record CheckProgramPublishReadinessQuery(Guid TrainingProgramId) : IRequest<RequestResponse<ProgramPublishReadinessDto>>;
}
