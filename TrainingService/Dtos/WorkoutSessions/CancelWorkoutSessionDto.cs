namespace TrainingService.Dtos.WorkoutSessions {
    public class CancelWorkoutSessionDto {

        public Guid UserId { get; set; }

        public Guid WorkoutSessionId { get; set; }
    }
}
