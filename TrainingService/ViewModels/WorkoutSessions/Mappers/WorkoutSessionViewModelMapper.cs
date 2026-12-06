using TrainingService.Dtos.WorkoutSessions;

namespace TrainingService.ViewModels.WorkoutSessions;

public static class WorkoutSessionViewModelMapper {



    public static StartWorkoutSessionDto ToDto(this StartWorkoutSessionVM viewModel) {
        return new StartWorkoutSessionDto {
            UserId = viewModel.UserId,
            ProgramWorkoutId = viewModel.ProgramWorkoutId
        };
    }


    public static RecordSessionExerciseDto ToDto(this RecordSessionExerciseVM viewModel,Guid sessionId,Guid workoutExerciseId) {
        return new RecordSessionExerciseDto {
            UserId = viewModel.UserId,
            WorkoutSessionId = sessionId,
            WorkoutExerciseId = workoutExerciseId,
            CompletedSets = viewModel.CompletedSets,
            CompletedReps = viewModel.CompletedReps,
            DurationSeconds = viewModel.DurationSeconds,
            WeightKg = viewModel.WeightKg,
            IsSkipped = viewModel.IsSkipped
        };
    }

    public static FinishWorkoutSessionDto ToDto(this FinishWorkoutSessionVM viewModel,Guid sessionId) {
        return new FinishWorkoutSessionDto {
            UserId = viewModel.UserId,
            WorkoutSessionId = sessionId,
            IsConfirmed = viewModel.IsConfirmed
        };
    }

    public static CancelWorkoutSessionDto ToDto(this CancelWorkoutSessionVM viewModel,Guid sessionId) {
        return new CancelWorkoutSessionDto {
            UserId = viewModel.UserId,
            WorkoutSessionId = sessionId
        };
    }

    public static WorkoutSessionVM ToVM(this WorkoutSessionDto dto) {
        return new WorkoutSessionVM {
            Id = dto.Id,
            UserId = dto.UserId,
            UserTrainingProgramId = dto.UserTrainingProgramId,
            ProgramWorkoutId = dto.ProgramWorkoutId,
            Status = dto.Status,
            StartedAt = dto.StartedAt,
            CompletedAt = dto.CompletedAt,
            CanceledAt = dto.CanceledAt
        };
    }
}
