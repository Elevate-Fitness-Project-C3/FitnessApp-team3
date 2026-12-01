using MediatR;
using TrainingService.Dtos.Shared;

namespace TrainingService.Features.TrainingPrograms.PublishTrainingProgram {
    public record PublishTrainingProgramOrchestrator  (Guid TrainingProgramId) : IRequest<RequestResponse<Guid>>;
    
}
