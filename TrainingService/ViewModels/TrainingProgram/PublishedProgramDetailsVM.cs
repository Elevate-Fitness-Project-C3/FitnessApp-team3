using FitnessProfileService.Common.Enums;
using TrainingService.Domain.Enums;
using TrainingService.ViewModels.ProgramWorkouts;

namespace TrainingService.ViewModels.TrainingProgram {
    public class PublishedProgramDetailsVM {

        public Guid Id { get; set; }

        public string Title { get; set; }

        public FitnessGoal Goal { get; set; }

        public TrainingLevel RequiredLevel { get; set; }

        public int DurationWeeks { get; set; }

        public int DaysPerWeek { get; set; }

        public ProgramAccessType AccessType { get; set; }

        public bool IsLocked { get; set; }

        public List<ProgramWorkoutSlotVM> Slots { get; set; }

    }
}
