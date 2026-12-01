namespace TrainingService.ViewModels.ProgramWorkouts {
    public class ProgramWorkoutSlotVM {

        public int WeekNumber { get; set; }

        public int DayNumber { get; set; }

        public Guid WorkoutId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;


    }
}
