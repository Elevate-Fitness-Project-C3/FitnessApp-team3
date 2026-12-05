namespace TrainingService.Dtos.TrainingPrograms.ActiveProgram {
    public class ProgramWeekDto {
        public int WeekNumber { get; set; }

        public List<ProgramSlotDto> Days { get; set; } = new();
    }
}
