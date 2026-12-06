using TrainingService.Domain.Enums;

namespace TrainingService.Dtos.WorkoutSessions {
    public class WorkoutSessionDto {

        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid UserTrainingProgramId { get; set; }

        public Guid ProgramWorkoutId { get; set; }

        public WorkoutSessionStatus Status { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? CanceledAt { get; set; }


    }
}
