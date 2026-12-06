namespace TrainingService.ViewModels.WorkoutSessions {
    public class RecordSessionExerciseVM {

        public Guid UserId { get; set; }

        public int? CompletedSets { get; set; }

        public int? CompletedReps { get; set; }

        public int? DurationSeconds { get; set; }

        public decimal? WeightKg { get; set; }

        public bool IsSkipped { get; set; }

    }
}
