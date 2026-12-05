namespace TrainingService.Dtos.TrainingPrograms.ActiveProgram {
    public class NextSuggestedSlotDto {
        public Guid ProgramWorkoutId { get; set; }

        public int WeekNumber { get; set; }

        public int DayNumber { get; set; }

        public Guid WorkoutId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;


    }
}
