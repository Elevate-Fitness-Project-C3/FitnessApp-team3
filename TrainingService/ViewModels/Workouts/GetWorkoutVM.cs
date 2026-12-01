using TrainingService.Domain.Enums;

namespace TrainingService.ViewModels.Workouts {
    public class GetWorkoutVM {

        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public TrainingLevel Difficulty { get; set; }
        public int EstimatedDurationMinutes { get; set; }
    }
}
