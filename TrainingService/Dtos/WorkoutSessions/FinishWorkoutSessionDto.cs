namespace TrainingService.Dtos.WorkoutSessions {
    public class FinishWorkoutSessionDto {

        public Guid UserId { get; set; }

        public Guid WorkoutSessionId { get; set; }

        public bool IsConfirmed { get; set; }
    }
}
