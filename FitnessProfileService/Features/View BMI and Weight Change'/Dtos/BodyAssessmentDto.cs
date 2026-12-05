namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos
{
    public class BodyAssessmentDto
    {
        public decimal? Bmi { get; set; }
        public string BmiStatus { get; set; } = string.Empty;
        public string BmiUnit { get; set; } = "kg/m²";

        public decimal? WeightChangeKg { get; set; }
        public string WeightChangeStatus { get; set; } = string.Empty;
        public string WeightUnit { get; set; } = "kg";
    }
}
