using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.StartWorkoutSession {
    public record StartWorkoutSessionCommand (StartWorkoutSessionDto Dto) : IRequest<RequestResponse<WorkoutSessionDto>>;
    
}
