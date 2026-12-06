using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.CancelWorkoutSession {
    public record CancelWorkoutSessionCommand( CancelWorkoutSessionDto Dto): IRequest<RequestResponse<WorkoutSessionDto>>;
}