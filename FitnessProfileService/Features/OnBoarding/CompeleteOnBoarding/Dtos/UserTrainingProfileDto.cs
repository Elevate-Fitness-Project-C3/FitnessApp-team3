using FitnessProfileService.Common.Enums;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Dtos
{
    public class UserTrainingProfileDto
    {
        public Guid UserId { get; set; }
        public PrimaryGoal PrimaryGoal { get; set; }
        public int? AvailableDaysPerWeek { get; set; }
    }
}
