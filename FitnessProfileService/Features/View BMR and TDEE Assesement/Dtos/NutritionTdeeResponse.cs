namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos
{
    public class NutritionTdeeResponse
    {
        public Guid UserId { get; set; }
        public decimal TdeeCaloriesPerDay { get; set; }
        public DateTime CalculatedAt { get; set; }
    }
}
