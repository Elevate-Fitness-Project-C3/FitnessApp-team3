using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.FinishWorkoutSession {
    public record FinishWorkoutSessionCommand (FinishWorkoutSessionDto Dto) : IRequest<RequestResponse<WorkoutSessionDto>> {
    }
}
