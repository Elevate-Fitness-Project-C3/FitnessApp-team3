using TrainingService.Domain.Enums;

namespace TrainingService.Dtos.Workouts {
    public class GetWorkoutDto {

        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public TrainingLevel Difficulty { get; set; }
        public int EstimatedDurationMinutes { get; set; }



    }
}
