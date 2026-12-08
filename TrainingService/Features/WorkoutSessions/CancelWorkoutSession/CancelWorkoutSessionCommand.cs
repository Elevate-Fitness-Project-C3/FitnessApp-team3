using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.CancelWorkoutSession {
    public record CancelWorkoutSessionCommand( Guid userId , Guid workoutSessionId ) : IRequest<RequestResponse<WorkoutSessionDto>>;
}