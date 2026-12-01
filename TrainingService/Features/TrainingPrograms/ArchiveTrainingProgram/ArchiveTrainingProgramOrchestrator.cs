using MediatR;
using TrainingService.Dtos.Shared;

namespace TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram {
    public record ArchiveTrainingProgramOrchestrator (Guid ProgramId) : IRequest<RequestResponse<Guid>>;
    
}
