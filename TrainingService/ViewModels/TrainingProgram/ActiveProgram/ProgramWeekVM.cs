
namespace TrainingService.ViewModels.TrainingProgram.ActiveProgram {
    public class ProgramWeekVM {

        public int WeekNumber { get; set; }

        public List<ProgramSlotVM> Days { get; set; } = new();
    }
}
