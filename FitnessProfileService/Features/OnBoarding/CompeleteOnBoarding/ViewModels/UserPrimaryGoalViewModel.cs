using FitnessProfileService.Common.Enums;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.ViewModels
{
    public class UserPrimaryGoalViewModel
    {
        public Guid UserId { get; set; }
        public PrimaryGoal PrimaryGoal { get; set; }
    }
}
