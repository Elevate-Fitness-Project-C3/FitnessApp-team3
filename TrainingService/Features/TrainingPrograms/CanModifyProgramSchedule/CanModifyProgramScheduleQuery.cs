using MediatR;
using TrainingService.Dtos.Shared;

namespace TrainingService.Features.TrainingPrograms.CanModifyProgramSchedule {
    public record CanModifyProgramScheduleQuery(Guid TrainingProgramId) : IRequest<RequestResponse<bool>>;

}
