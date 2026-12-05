
namespace TrainingService.ViewModels.TrainingProgram.ActiveProgram {
    public class ActiveProgramScheduleVM {

        public Guid UserTrainingProgramId { get; set; }

        public Guid TrainingProgramId { get; set; }

        public string Title { get; set; } = string.Empty;

        public int DurationWeeks { get; set; }

        public int DaysPerWeek { get; set; }

        public int TotalSlots { get; set; }

        public int CompletedSlots { get; set; }

        public decimal ProgressPercent { get; set; }

       public NextSuggestedSlotVM? NextSuggestedSlot { get; set; }

        public List<ProgramWeekVM> Weeks { get; set; } = new();


    }
}
