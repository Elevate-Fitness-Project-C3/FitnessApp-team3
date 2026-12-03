namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.ViewModels
{
    public class NutritionTdeeViewModel
    {
        public Guid UserId { get; set; }
        public decimal TdeeCaloriesPerDay { get; set; }
        public DateTime CalculatedAt { get; set; }
    }
}
