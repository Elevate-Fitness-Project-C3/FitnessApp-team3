namespace TrainingService.ViewModels.TrainingProgram.ActiveProgram {
    public class ProgramSlotVM {

        public Guid ProgramWorkoutId { get; set; }

        public int DayNumber { get; set; }

        public Guid WorkoutId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
    }
}
