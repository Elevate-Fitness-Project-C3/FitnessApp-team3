using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions.RecordSessionExercise {
    public record RecordSessionExerciseCommand(RecordSessionExerciseDto Dto): IRequest<RequestResponse<Guid>>;
}
