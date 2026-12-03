using FitnessProfileService.Common.Enums;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Dtos
{
    public class FitnessProfileAssessmentDto
    {
        public Gender Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public PhysicalActivityLevel PhysicalActivityLevel { get; set; }
    }
}
