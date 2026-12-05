using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Dtos.TrainingPrograms.ActiveProgram;
using TrainingService.Dtos.WorkoutPrograms;
using TrainingService.ViewModels.ProgramWorkouts;
using TrainingService.ViewModels.Shared;
using TrainingService.ViewModels.TrainingProgram.ActiveProgram;

namespace TrainingService.ViewModels.TrainingProgram;

public static class Mapper{
    public static CreateTrainingProgramDto ToDto(this CreateTrainingProgramVM viewModel){
        return new CreateTrainingProgramDto{
            Title = viewModel.Title,
            Description = viewModel.Description,
            Status = viewModel.Status,
            Goal = viewModel.Goal,
            RequiredLevel = viewModel.RequiredLevel,
            DurationWeeks = viewModel.DurationWeeks,
            DaysPerWeek = viewModel.DaysPerWeek,
            AccessType = viewModel.AccessType
        };
    }
    public static GetTrainingProgramVM ToViewModel(this GetTrainingProgramDto dto){
        return new GetTrainingProgramVM{
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Goal = dto.Goal,
            RequiredLevel = dto.RequiredLevel,
            DurationWeeks = dto.DurationWeeks,
            DaysPerWeek = dto.DaysPerWeek,
            AccessType = dto.AccessType,
            IsLocked = dto.IsLocked
        };
    }

    public static AssignWorkoutToProgramDto ToDto(this AssignWorkoutToProgramVM viewModel,Guid programId) {

        return new AssignWorkoutToProgramDto {
            TrainingProgramId = programId,
            WorkoutId = viewModel.WorkoutId,
            WeekNumber = viewModel.WeekNumber,
            DayNumber = viewModel.DayNumber
        };
    }

    public static ProgramPublishReadinessVM ToVM(this ProgramPublishReadinessDto dto) {
        return new ProgramPublishReadinessVM {
            TrainingProgramId = dto.TrainingProgramId,
            IsReady = dto.IsReady,
            RequiredSlots = dto.RequiredSlots,
            AssignedSlots = dto.AssignedSlots,
            Errors = dto.Errors
        };

    }

         public static PublishedProgramDetailsVM ToVM(this PublishedProgramDetailsDto dto) {
        return new PublishedProgramDetailsVM {
            Id = dto.Id,
            Title = dto.Title,
            Goal = dto.Goal,
            RequiredLevel = dto.RequiredLevel,
            DurationWeeks = dto.DurationWeeks,
            DaysPerWeek = dto.DaysPerWeek,
            AccessType = dto.AccessType,
            IsLocked = dto.IsLocked,
            Slots = dto.Slots.Select(slot => new ProgramWorkoutSlotVM {
                WeekNumber = slot.WeekNumber,
                DayNumber = slot.DayNumber,
                WorkoutId = slot.WorkoutId,
                WorkoutName = slot.WorkoutName
            }).ToList()
        };
    }
 


    public static ActiveProgramScheduleVM ToVM(this ActiveProgramScheduleDto dto) {

        return new ActiveProgramScheduleVM {
            UserTrainingProgramId = dto.UserTrainingProgramId,
            TrainingProgramId = dto.TrainingProgramId,
            Title = dto.Title,
            DurationWeeks = dto.DurationWeeks,
            DaysPerWeek = dto.DaysPerWeek,
            TotalSlots = dto.TotalSlots,
            CompletedSlots = dto.CompletedSlots,
            ProgressPercent = dto.ProgressPercent,
            NextSuggestedSlot = dto.NextSuggestedSlot?.ToVM(),
            Weeks = dto.Weeks
                .Select(week => week.ToVM())
                .ToList()
        };
    }

    public static ProgramWeekVM ToVM(this ProgramWeekDto dto) {
        return new ProgramWeekVM {
            WeekNumber = dto.WeekNumber,

            Days = dto.Days
                .Select(day => day.ToVM())
                .ToList()
        };
    }

    public static ProgramSlotVM ToVM(this ProgramSlotDto dto) {
        return new ProgramSlotVM {
            ProgramWorkoutId = dto.ProgramWorkoutId,
            DayNumber = dto.DayNumber,
            WorkoutId = dto.WorkoutId,
            WorkoutName = dto.WorkoutName,
            IsCompleted = dto.IsCompleted
        };
    }

    public static NextSuggestedSlotVM ToVM(
        this NextSuggestedSlotDto dto) {
        return new NextSuggestedSlotVM {
            ProgramWorkoutId = dto.ProgramWorkoutId,
            WeekNumber = dto.WeekNumber,
            DayNumber = dto.DayNumber,
            WorkoutId = dto.WorkoutId,
            WorkoutName = dto.WorkoutName
        };
    }
}