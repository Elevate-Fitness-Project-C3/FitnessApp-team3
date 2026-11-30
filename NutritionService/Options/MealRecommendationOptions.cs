using System.ComponentModel.DataAnnotations;

namespace NutritionService.Options
{
    public sealed class MealRecommendationOptions
    {
        public const string SectionName =
            "MealRecommendations";

        [Required(AllowEmptyStrings = false)]
        public string SingleMealNote { get; set; } =
            "These are individual meal suggestions " +
            "from the active catalog, not a full-day " +
            "meal plan. A single meal covers only a " +
            "portion of your daily calorie estimate.";

        [Range(0.01, 1.0,
            ErrorMessage =
                "BreakfastShare must be between " +
                "0.01 and 1.0.")]
        public decimal BreakfastShare { get; set; } = 0.25m;

        [Range(0.01, 1.0,
            ErrorMessage =
                "LunchShare must be between " +
                "0.01 and 1.0.")]
        public decimal LunchShare { get; set; } = 0.35m;

        [Range(0.01, 1.0,
            ErrorMessage =
                "DinnerShare must be between " +
                "0.01 and 1.0.")]
        public decimal DinnerShare { get; set; } = 0.30m;

        [Range(0.01, 1.0,
            ErrorMessage =
                "SnackShare must be between " +
                "0.01 and 1.0.")]
        public decimal SnackShare { get; set; } = 0.10m;

        [Range(0.01, 1.0,
            ErrorMessage =
                "DefaultShare must be between " +
                "0.01 and 1.0.")]
        public decimal DefaultShare { get; set; } = 0.25m;
    }
}