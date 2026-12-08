using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.WorkoutSessions.FinishWorkoutSession {
    public class FinishWorkoutSessionCommandHandler : IRequestHandler<FinishWorkoutSessionCommand, RequestResponse<WorkoutSessionDto>> {


        private readonly IGenericRepository<WorkoutSession>     workoutSessionRepository;

        private readonly IGenericRepository<SessionExercise> sessionExerciseRepository;

        private readonly IUnitOfWork unitOfWork;

        public FinishWorkoutSessionCommandHandler(IGenericRepository<WorkoutSession> workoutSessionRepository, IGenericRepository<SessionExercise> sessionExerciseRepository, IUnitOfWork unitOfWork) {
            this.workoutSessionRepository = workoutSessionRepository;
            this.sessionExerciseRepository = sessionExerciseRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<WorkoutSessionDto>> Handle(FinishWorkoutSessionCommand request, CancellationToken cancellationToken) {

            if (request == null) 
                throw new ArgumentNullException(nameof(request));


            if (request.Dto == null) 
                throw new ArgumentNullException(nameof(request.Dto));


            var dto = request.Dto;
            var userId = request.UserId;



            if (userId == Guid.Empty || dto.WorkoutSessionId == Guid.Empty) 
               return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "User ID and session ID are required."
                };


            if (!dto.IsConfirmed) 
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Workout session finish confirmation is required."
                };

            var session = await workoutSessionRepository.GetAll().AsTracking().FirstOrDefaultAsync(x =>
                   x.Id == dto.WorkoutSessionId &&
                   x.UserId == userId &&
                   !x.IsDeleted,
                   cancellationToken);

            if (session == null) 
               return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Workout session not found."
                };
            
            if (session.Status != WorkoutSessionStatus.InProgress) 
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 409,
                    Message = "Only in-progress sessions can be completed."
                };
            
            var hasPerformedExercise = await sessionExerciseRepository.GetAll().AsNoTracking().AnyAsync(x =>
                    x.WorkoutSessionId == session.Id &&
                    !x.IsDeleted &&
                    !x.IsSkipped &&(
                    (x.WorkoutExercise.Exercise.TrackingType == ExerciseTrackingType.Reps && x.CompletedSets > 0 && x.CompletedReps > 0 ) ||
                    (x.WorkoutExercise.Exercise.TrackingType == ExerciseTrackingType.Duration && x.DurationSeconds > 0 ) ||
                    (x.WorkoutExercise.Exercise.TrackingType == ExerciseTrackingType.RepsAndWeight && x.CompletedSets > 0 && x.CompletedReps > 0 && x.WeightKg != null && x.WeightKg >= 0)
                    ), cancellationToken);

            if (!hasPerformedExercise) 
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "At least one performed exercise is required to complete the session."
                };
            

            var now = DateTime.UtcNow;
            session.Status = WorkoutSessionStatus.Completed;
            session.CompletedAt = now;
            session.UpdatedAt = now;

            try {
                await unitOfWork.SaveChangesAsync();
            } catch (DbUpdateConcurrencyException) {
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 409,
                    Message = "Workout session status has already changed."
                };
            }

            return new RequestResponse<WorkoutSessionDto> {
                Success = true,
                StatusCode = 200,
                Message = "Workout session completed successfully.",
                Data = new WorkoutSessionDto {
                    Id = session.Id,
                    UserId = session.UserId,
                    UserTrainingProgramId = session.UserTrainingProgramId,
                    ProgramWorkoutId = session.ProgramWorkoutId,
                    Status = session.Status,
                    StartedAt = session.StartedAt,
                    CompletedAt = session.CompletedAt,
                    CanceledAt = session.CanceledAt
                }
            };
        }
    }
}