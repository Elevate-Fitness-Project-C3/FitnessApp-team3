namespace TrainingService.Dtos.WorkoutSessions {
    public class StartWorkoutSessionDto {
        public Guid UserId { get; set; }

        public Guid ProgramWorkoutId { get; set; }
    }
}
