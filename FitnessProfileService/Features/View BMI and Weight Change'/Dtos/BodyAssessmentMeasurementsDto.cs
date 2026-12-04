namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.Dtos
{
    public class BodyAssessmentMeasurementsDto
    {
        public decimal? LatestHeightCm { get; set; }
        public decimal? LatestWeightKg { get; set; }
        public decimal? PreviousWeightKg { get; set; }
    }
}
