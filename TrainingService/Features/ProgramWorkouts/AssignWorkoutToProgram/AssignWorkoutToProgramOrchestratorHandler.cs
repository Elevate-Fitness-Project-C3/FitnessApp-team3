using MediatR;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Features.ProgramWorkouts.CheckIfProgramWorkoutSlotExists;
using TrainingService.Features.ProgramWorkouts.CreateWorkoutProgram;
using TrainingService.Features.TrainingPrograms.CheckTrainingProgramIsExist;
using TrainingService.Features.Workouts.CheckWorkoutIsExist;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.ProgramWorkouts.AssignWorkoutToProgram {
    public class AssignWorkoutToProgramOrchestratorHandler : IRequestHandler<AssignWorkoutToProgramOrchestrator, RequestResponse<Guid>> {

        private readonly IMediator mediator;
        private readonly IUnitOfWork unitOfWork;

        public AssignWorkoutToProgramOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork) {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> Handle(AssignWorkoutToProgramOrchestrator request, CancellationToken cancellationToken) {

            if (request == null || request.RequestDto == null)
                return new RequestResponse<Guid> {
                    Data = Guid.Empty,
                    StatusCode = 400,
                    Message = "Request cannot be null."

                };

            if (request.RequestDto.TrainingProgramId == Guid.Empty)
                return new RequestResponse<Guid> {
                    Data = Guid.Empty,
                    StatusCode = 400,
                    Message = "Training program ID is required."

                };

            if (request.RequestDto.WorkoutId == Guid.Empty)
                return new RequestResponse<Guid> {
                    Data = Guid.Empty,
                    StatusCode = 400,
                    Message = "Workout ID is required."

                };


            await unitOfWork.BeginTransactionAsync();
            try {

                // 1. Check training program
                var trainingProgram = await mediator.Send(new GetTrainingProgramDaysAndWeeksQuery(request.RequestDto.TrainingProgramId), cancellationToken);

                if (!trainingProgram.Success || trainingProgram.Data == null) {

                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 404,
                        Message = "Training program not found."
                    };
                }

                if (trainingProgram.Data.Status != TrainingProgramStatus.Draft) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 409,
                        Message = "Only draft programs can be modified."
                    };
                }
                // 2. Check workout 
                var workout = await mediator.Send(new CheckWorkoutIsExistQuery(request.RequestDto.WorkoutId), cancellationToken);

                if (!workout.Success || !workout.Data) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 404,
                        Message = "Workout  not found."
                    };
                }


                // 3. Validate week number
                if (request.RequestDto.WeekNumber < 1 || request.RequestDto.WeekNumber > trainingProgram.Data.DurationWeeks) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = $"Week number must be between 1 and {trainingProgram.Data.DurationWeeks}."
                    };

                }
                // 4. Validate day number
                if (request.RequestDto.DayNumber < 1 || request.RequestDto.DayNumber > trainingProgram.Data.DaysPerWeek) {

                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = $"Day number must be between 1 and {trainingProgram.Data.DaysPerWeek}."
                    };
                }
                // 5. Validate duplicate slot
                var slotExists = await mediator.Send(
                    new CheckIfProgramWorkoutSlotExistsQuery(
                        request.RequestDto.TrainingProgramId,
                        request.RequestDto.WeekNumber,
                        request.RequestDto.DayNumber), cancellationToken);

                if (!slotExists.Success) {
                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = slotExists.StatusCode,
                        Message = slotExists.Message
                    };
                }

                if (slotExists.Data) {
                    await unitOfWork.RollbackTransactionAsync();

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 409,
                        Message = "This slot is already occupied."
                    };
                }

                // 6. Assign Workout
                var result =  await mediator.Send(new CreateWorkoutProgramCommand(request.RequestDto), cancellationToken);

                if (!result.Success) {
                    await unitOfWork.RollbackTransactionAsync();
                    return result;
                }

                await unitOfWork.CommitTransactionAsync();

                return result;


            } catch {
                await unitOfWork.RollbackTransactionAsync();

                throw;
            }
        }
    }
}

