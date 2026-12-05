using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms.ActiveProgram;

namespace TrainingService.Features.TrainingPrograms.GetActiveProgramSchedule {
    public record GetActiveProgramScheduleQuery(Guid UserId): IRequest<RequestResponse<ActiveProgramScheduleDto>>;

}
