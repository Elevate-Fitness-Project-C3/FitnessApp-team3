namespace TrainingService.Dtos.WorkoutPrograms {
    public class ProgramWorkoutSlotDto {

        public int WeekNumber { get; set; }

        public int DayNumber { get; set; }

        public Guid WorkoutId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;


    }
}
