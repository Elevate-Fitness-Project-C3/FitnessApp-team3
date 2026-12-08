namespace TrainingService.Dtos.FitnessProfile {
    public class UserGoalDto {

        public Guid UserId { get; set; }

        public int PrimaryGoal { get; set; }

        public int? AvailableDaysPerWeek { get; set; }

    }
}
