using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;

namespace TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram {

    public record ChangeTrainingProgramStatusCommand (Guid TrainingProgramId, TrainingProgramStatus Status) : IRequest<RequestResponse<Guid>>;

}
