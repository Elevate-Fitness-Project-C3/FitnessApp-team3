namespace FitnessProfileService.Common.Calculations
{
    public static class WeightChangeCalculator
    {
        public static decimal? Calculate(
            decimal? latestWeightKg,
            decimal? previousWeightKg)
        {
            if (latestWeightKg is null || previousWeightKg is null)
                return null;

            return Math.Round(
                latestWeightKg.Value - previousWeightKg.Value,
                1,
                MidpointRounding.AwayFromZero);
        }

        public static string GetStatus(decimal? weightChange)
        {
            return weightChange.HasValue
                ? "Calculated"
                : "InsufficientData";
        }
    }
}
