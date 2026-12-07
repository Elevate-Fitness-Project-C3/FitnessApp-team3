using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.StartWorkoutSession {
    public record StartWorkoutSessionCommand (Guid userId , Guid programWorkoutId) : IRequest<RequestResponse<WorkoutSessionDto>>;
    
}
