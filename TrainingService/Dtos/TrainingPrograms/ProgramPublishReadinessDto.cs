namespace TrainingService.Dtos.TrainingPrograms {
    public class ProgramPublishReadinessDto {

        public Guid TrainingProgramId { get; set; }

        public bool IsReady { get; set; }

        public long RequiredSlots { get; set; }

        public int AssignedSlots { get; set; }

        public List<string> Errors { get; set; } = new();


    }
}
