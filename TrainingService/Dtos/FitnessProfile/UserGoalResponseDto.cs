namespace TrainingService.Dtos.FitnessProfile {
    public class UserGoalResponseDto {

        public bool Success { get; set; }

        public int StatusCode { get; set; }

        public string? Message { get; set; }

        public UserGoalDto? Data { get; set; }


    }
}
