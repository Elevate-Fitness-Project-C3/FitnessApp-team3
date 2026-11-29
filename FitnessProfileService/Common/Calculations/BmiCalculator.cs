namespace FitnessProfileService.Common.Calculations
{
    public static class BmiCalculator
    {
        public static decimal? Calculate(decimal? weightKg, decimal? heightCm)
        {
            if (weightKg is null || heightCm is null ||
                weightKg <= 0 || heightCm <= 0)
                return null;

            var heightMeters = heightCm.Value / 100m;

            var bmi = weightKg.Value / (heightMeters * heightMeters);

            return Math.Round(bmi, 1, MidpointRounding.AwayFromZero);
        }
        public static string GetBmiStatus(decimal? bmi)
        {
            return bmi.HasValue
                ? "Calculated"
                : "InsufficientData";
        }

    }
}
