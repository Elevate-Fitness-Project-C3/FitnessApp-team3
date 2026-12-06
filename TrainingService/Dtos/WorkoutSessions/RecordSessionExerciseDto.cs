namespace TrainingService.Dtos.WorkoutSessions {
    public class RecordSessionExerciseDto {

        public Guid UserId { get; set; }

        public Guid WorkoutSessionId { get; set; }

        public Guid WorkoutExerciseId { get; set; }

        public int? CompletedSets { get; set; }

        public int? CompletedReps { get; set; }

        public int? DurationSeconds { get; set; }

        public decimal? WeightKg { get; set; }

        public bool IsSkipped { get; set; }

    }
}
