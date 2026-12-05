using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms.ActiveProgram;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.GetActiveProgramSchedule {
    public class GetActiveProgramScheduleQueryHandler : IRequestHandler<GetActiveProgramScheduleQuery, RequestResponse<ActiveProgramScheduleDto>> {

        private readonly IGenericRepository<UserTrainingProgram> userTrainingProgramRepository;

        private readonly IGenericRepository<ProgramWorkout> programWorkoutRepository;

        private readonly IGenericRepository<WorkoutSession> workoutSessionRepository;

        public GetActiveProgramScheduleQueryHandler (IGenericRepository<UserTrainingProgram> userTrainingProgramRepository,
            IGenericRepository<ProgramWorkout> programWorkoutRepository , IGenericRepository<WorkoutSession> workoutSessionRepository) {

            this.userTrainingProgramRepository = userTrainingProgramRepository;
            this.programWorkoutRepository = programWorkoutRepository;
            this.workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<RequestResponse<ActiveProgramScheduleDto>> Handle(GetActiveProgramScheduleQuery request, CancellationToken cancellationToken) {

            // 1. Validate Request
            if (request == null)
                throw new ArgumentNullException(nameof(request));


            // 2. Validate User ID
            if (request.UserId == Guid.Empty)
                return new RequestResponse<ActiveProgramScheduleDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "User ID cannot be empty."
                };


            // 3. Retrieve Active User
            var activeUserTraining = await userTrainingProgramRepository
                .GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.UserId == request.UserId &&
                    x.Status == UserTrainingProgramStatus.Active &&
                    !x.IsDeleted).Select(x => new {
                    UserTrainingId = x.Id,
                    x.TrainingProgramId,
                    x.TrainingProgram.Title,
                    x.TrainingProgram.DurationWeeks,
                    x.TrainingProgram.DaysPerWeek
                })
                .FirstOrDefaultAsync(cancellationToken);


            // 4. Check Active Attempt Existence
            if (activeUserTraining == null)
                return new RequestResponse<ActiveProgramScheduleDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "No active training program found."
                };


            // 5. Retrieve Ordered Program Slots
            var programSlots = await programWorkoutRepository
                .GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.TrainingProgramId == activeUserTraining.TrainingProgramId &&
                    !x.IsDeleted)
                .OrderBy(x => x.WeekNumber)
                .ThenBy(x => x.DayNumber)
                .Select(x => new {
                    ProgramWorkoutId = x.Id,
                    x.WeekNumber,
                    x.DayNumber,
                    x.WorkoutId,
                    WorkoutName = x.Workout.Title
                })
                .ToListAsync(cancellationToken);


            // 6. Retrieve Distinct Completed Slots
            var completedSlotIds = await workoutSessionRepository
                .GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.UserTrainingProgramId == activeUserTraining.UserTrainingId &&
                    x.Status == WorkoutSessionStatus.Completed &&
                    !x.IsDeleted)
                .Select(x => x.ProgramWorkoutId)
                .Distinct()
                .ToListAsync(cancellationToken);


            var completedSlotSet = completedSlotIds.ToHashSet();


            // 7. Calculate Total and Completed Slots
            var totalSlots = programSlots.Count;

            var completedSlots = programSlots.Count(x =>
                completedSlotSet.Contains(x.ProgramWorkoutId));


            // 8. Calculate Completion Percentage
            var progressPercent = totalSlots == 0 ? 0m
                : Math.Round((decimal)completedSlots / totalSlots * 100,2);


            // 9. Determine Next Suggested Slot
            var nextSlot = programSlots.FirstOrDefault(x => !completedSlotSet.Contains(x.ProgramWorkoutId));

            var nextSuggestedSlot = nextSlot == null ? null
                : new NextSuggestedSlotDto {
                    ProgramWorkoutId = nextSlot.ProgramWorkoutId,
                    WeekNumber = nextSlot.WeekNumber,
                    DayNumber = nextSlot.DayNumber,
                    WorkoutId = nextSlot.WorkoutId,
                    WorkoutName = nextSlot.WorkoutName
                };


            // 10. Group Schedule By Week
            var weeks = programSlots
                .GroupBy(x => x.WeekNumber)
                .OrderBy(x => x.Key)
                .Select(week => new ProgramWeekDto {
                    WeekNumber = week.Key,
                    Days = week
                        .OrderBy(x => x.DayNumber)
                        .Select(slot => new ProgramSlotDto {
                            ProgramWorkoutId = slot.ProgramWorkoutId,
                            DayNumber = slot.DayNumber,
                            WorkoutId = slot.WorkoutId,
                            WorkoutName = slot.WorkoutName,
                            IsCompleted = completedSlotSet.Contains(slot.ProgramWorkoutId)
                        }).ToList()
                }).ToList();


            // 11. Build Schedule DTO
            var schedule = new ActiveProgramScheduleDto {
                UserTrainingProgramId = activeUserTraining.UserTrainingId,
                TrainingProgramId = activeUserTraining.TrainingProgramId,
                Title = activeUserTraining.Title,
                DurationWeeks = activeUserTraining.DurationWeeks,
                DaysPerWeek = activeUserTraining.DaysPerWeek,
                TotalSlots = totalSlots,
                CompletedSlots = completedSlots,
                ProgressPercent = progressPercent,
                NextSuggestedSlot = nextSuggestedSlot,
                Weeks = weeks
            };


            // 12. Return Response
            return new RequestResponse<ActiveProgramScheduleDto> {
                Data = schedule,
                Success = true,
                StatusCode = 200,
                Message = "Active program schedule retrieved successfully."
            };
        }
    }
}

