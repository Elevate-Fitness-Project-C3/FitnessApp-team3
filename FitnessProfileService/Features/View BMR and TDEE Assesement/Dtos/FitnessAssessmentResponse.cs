namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos
{
    public class FitnessAssessmentResponse
    {
        public bool IsAvailable { get; set; }

        public decimal? BmrCaloriesPerDay { get; set; }

        public decimal? TdeeCaloriesPerDay { get; set; }

        public int? Age { get; set; }

        public string? UnavailableReason { get; set; }

        public string CalculationMethod { get; set; }
            = "Mifflin-St Jeor";

        public string Applicability { get; set; }
            = "Estimated values for adults only";
    }
}
