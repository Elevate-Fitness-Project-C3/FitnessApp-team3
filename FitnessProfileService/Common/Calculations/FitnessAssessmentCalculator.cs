using FitnessProfileService.Common.Enums;

namespace FitnessProfileService.Common.Calculations
{
    public static class FitnessAssessmentCalculator
    {
        public static decimal CalculateBmr(
            decimal weightKg,
            decimal heightCm,
            int age,
            Gender gender)
        {
            if (weightKg <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightKg));

            if (heightCm <= 0)
                throw new ArgumentOutOfRangeException(nameof(heightCm));

            if (age <= 0)
                throw new ArgumentOutOfRangeException(nameof(age));

            var genderAdjustment = gender switch
            {
                Gender.Male => 5m,
                Gender.Female => -161m,
                _ => throw new ArgumentOutOfRangeException(nameof(gender))
            };

            return (10m * weightKg)
                 + (6.25m * heightCm)
                 - (5m * age)
                 + genderAdjustment;
        }

        public static decimal CalculateTdee(
            decimal bmr,
            PhysicalActivityLevel activityLevel)
        {
            if (bmr <= 0)
                throw new ArgumentOutOfRangeException(nameof(bmr));

            return bmr * activityLevel.GetMultiplier();
        }


        public static int CalculateAge(DateOnly dateOfBirth, DateOnly currentDate)
        {
            if (dateOfBirth > currentDate)
                throw new ArgumentOutOfRangeException(nameof(dateOfBirth));

            var age = currentDate.Year - dateOfBirth.Year;

            if (currentDate < dateOfBirth.AddYears(age))
                age--;

            return age;
        }

    }
}
