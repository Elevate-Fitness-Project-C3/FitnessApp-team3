using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.TrainingPrograms.CheckProgramPublishReadiness {
    public class CheckProgramPublishReadinessQueryHandler: IRequestHandler<CheckProgramPublishReadinessQuery,RequestResponse<ProgramPublishReadinessDto>> {

        private readonly IGenericRepository<TrainingProgram>trainingProgramRepository;

        public CheckProgramPublishReadinessQueryHandler(IGenericRepository<TrainingProgram> trainingProgramRepository) {

            this.trainingProgramRepository = trainingProgramRepository;
        }

        public async Task<RequestResponse<ProgramPublishReadinessDto>> Handle(CheckProgramPublishReadinessQuery request,CancellationToken cancellationToken) {

            // 1. Validate Request
            if (request == null)
                throw new ArgumentNullException(nameof(request));


            // 2. Validate Training Program ID
            if (request.TrainingProgramId == Guid.Empty)
                return new RequestResponse<ProgramPublishReadinessDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Training program ID cannot be empty."
                };


            // 3. Retrieve Training Program and Slots
            var trainingProgram = await trainingProgramRepository
                .GetAll()
                .AsNoTracking()
                .Where(x =>
                    x.Id == request.TrainingProgramId &&
                    !x.IsDeleted)
                .Select(x => new {
                    x.Id,
                    x.Title,
                    x.Description,
                    x.Goal,
                    x.RequiredLevel,
                    x.AccessType,
                    x.Status,
                    x.DurationWeeks,
                    x.DaysPerWeek,

                    Slots = x.ProgramWorkouts
                        .Where(p => !p.IsDeleted)
                        .Select(p => new {
                            p.WeekNumber,
                            p.DayNumber,
                            p.WorkoutId,
                            IsWorkoutDeleted = p.Workout.IsDeleted
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);


            // 4. Check Program Existence
            if (trainingProgram == null)
                return new RequestResponse<ProgramPublishReadinessDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Training program not found."
                };

            if (trainingProgram.Status == TrainingProgramStatus.Published)
                return new RequestResponse<ProgramPublishReadinessDto> {
                    Success = false,
                    StatusCode = 409,
                    Message = "Training program is already published."
                };


            var errors = new List<string>();


            // 5. Validate Program Status
            if (trainingProgram.Status != TrainingProgramStatus.Draft)
                errors.Add("Only draft programs can be published.");


            // 6. Validate Required Details
            if (string.IsNullOrWhiteSpace(trainingProgram.Title))
                errors.Add("Program title is required.");

            if (string.IsNullOrWhiteSpace(trainingProgram.Description))
                errors.Add("Program description is required.");

            if (!Enum.IsDefined(trainingProgram.Goal))
                errors.Add("Program goal is invalid.");

            if (!Enum.IsDefined(trainingProgram.RequiredLevel))
                errors.Add("Program required level is invalid.");

            if (!Enum.IsDefined(trainingProgram.AccessType))
                errors.Add("Program access type is invalid.");


            // 7. Validate Duration and Days Per Week
            var isValidDuration = trainingProgram.DurationWeeks >= 1;

            var isValidDaysPerWeek = trainingProgram.DaysPerWeek >= 1 && trainingProgram.DaysPerWeek <= 7;

            if (!isValidDuration)
                errors.Add("Program duration must be at least one week.");

            if (!isValidDaysPerWeek)
                errors.Add("Days per week must be between 1 and 7.");


            // 8. Validate Required Slots Count

            var requiredSlots = isValidDuration && isValidDaysPerWeek ? (long)trainingProgram.DurationWeeks *trainingProgram.DaysPerWeek: 0L;

            var assignedSlots = trainingProgram.Slots.Count;

            if (isValidDuration && isValidDaysPerWeek && assignedSlots != requiredSlots) {errors.Add(
                    $"Program requires {requiredSlots} slots, " +
                    $"but {assignedSlots} slots are assigned.");
            }


            // 9. Validate Week and Day Numbers
            var hasInvalidSlots = trainingProgram.Slots.Any(x =>
                x.WeekNumber < 1 ||
                x.WeekNumber > trainingProgram.DurationWeeks ||
                x.DayNumber < 1 ||
                x.DayNumber > trainingProgram.DaysPerWeek);

            if (hasInvalidSlots)
                errors.Add("Program contains invalid week or day numbers.");


            // 10. Validate Duplicate Slots
            var hasDuplicateSlots = trainingProgram.Slots
                .GroupBy(x => new {
                    x.WeekNumber,
                    x.DayNumber
                })
                .Any(g => g.Count() > 1);

            if (hasDuplicateSlots)
                errors.Add("Program contains duplicate slots.");


            // 11. Validate Workout References
            var hasInvalidWorkouts = trainingProgram.Slots.Any(x =>
                x.IsWorkoutDeleted ||
                x.WorkoutId == Guid.Empty);

            if (hasInvalidWorkouts)
                errors.Add("Program contains invalid or deleted workouts.");


            // 12. Build Readiness DTO
            var readiness = new ProgramPublishReadinessDto {
                TrainingProgramId = trainingProgram.Id,
                IsReady = errors.Count == 0,
                RequiredSlots = requiredSlots,
                AssignedSlots = assignedSlots,
                Errors = errors
            };


            // 13. Return Response
            return new RequestResponse<ProgramPublishReadinessDto> {
                Data = readiness,
                Success = true,
                StatusCode = 200,
                Message = readiness.IsReady
                    ? "Program is ready to publish."
                    : "Program is not ready to publish."
            };
        }
    }
}