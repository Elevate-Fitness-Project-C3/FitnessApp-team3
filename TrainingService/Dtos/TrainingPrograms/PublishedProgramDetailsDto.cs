using FitnessProfileService.Common.Enums;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.WorkoutPrograms;

namespace TrainingService.Dtos.TrainingPrograms {
    public class PublishedProgramDetailsDto {

        public Guid Id { get; set; }

        public string Title { get; set; }

        public FitnessGoal Goal { get; set; }

        public TrainingLevel RequiredLevel { get; set; }

        public int DurationWeeks { get; set; }

        public int DaysPerWeek { get; set; }

        public ProgramAccessType AccessType { get; set; }

        public bool IsLocked { get; set; }

        public List<ProgramWorkoutSlotDto> Slots { get; set; } = new();

    }
}
