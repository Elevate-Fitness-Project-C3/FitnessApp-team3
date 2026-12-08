using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.WorkoutSessions.RecordSessionExercise {
    public class RecordSessionExerciseCommandHandler : IRequestHandler<RecordSessionExerciseCommand, RequestResponse<Guid>> {

        private readonly IGenericRepository<WorkoutSession> workoutSessionRepository;

        private readonly IGenericRepository<WorkoutExercise> workoutExerciseRepository;

        private readonly IGenericRepository<SessionExercise> sessionExerciseRepository;

        private readonly IUnitOfWork unitOfWork;

        public RecordSessionExerciseCommandHandler(IGenericRepository<WorkoutExercise> workoutExerciseRepository , IGenericRepository<WorkoutSession> workoutSessionRepository ,
           IGenericRepository<SessionExercise> sessionExerciseRepository, IUnitOfWork unitOfWork) {

            this.workoutExerciseRepository = workoutExerciseRepository;
            this.workoutSessionRepository = workoutSessionRepository;
            this.sessionExerciseRepository = sessionExerciseRepository;
            this.unitOfWork = unitOfWork;
            
        }
        public async Task<RequestResponse<Guid>> Handle(RecordSessionExerciseCommand request, CancellationToken cancellationToken) {

            if(request == null) 
                throw new ArgumentNullException(nameof(request));


            if (request.Dto == null)
                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Record session exercise dto cannot be null"
                };

            var userId = request.UserId;
            var dto = request.Dto;

            if (userId == Guid.Empty || dto.WorkoutSessionId == Guid.Empty ||dto.WorkoutExerciseId == Guid.Empty) 
               return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 400,
                    Message = "User, session and workout exercise IDs are required."
                };



            var session = await workoutSessionRepository.GetAll().AsNoTracking().Where(x =>
                    x.Id == dto.WorkoutSessionId &&
                    x.UserId == userId &&
                    !x.IsDeleted).Select(x => new {
                    x.Id,
                    x.Status,
                    x.ProgramWorkout.WorkoutId
                }).FirstOrDefaultAsync(cancellationToken);


            if (session == null) 
                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Workout session not found."
                };


            if (session.Status != WorkoutSessionStatus.InProgress) {

                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 409,
                    Message = "Only in-progress sessions can be modified."
                };
            }

            var workoutExercise = await workoutExerciseRepository.GetAll().AsNoTracking().Where(x =>
                    x.Id == dto.WorkoutExerciseId &&
                    x.WorkoutId == session.WorkoutId &&
                    !x.IsDeleted).Select(x => new {
                    x.Id,
                    x.Exercise.TrackingType
                }).FirstOrDefaultAsync(cancellationToken);

            if (workoutExercise == null) 

                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Exercise does not belong to this workout."
                };

            if (dto.CompletedSets < 0 || dto.CompletedReps < 0 || dto.DurationSeconds < 0 ||dto.WeightKg < 0) 
                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Performance values cannot be negative."
                };


            if (!dto.IsSkipped) {
                switch (workoutExercise.TrackingType) {
                    case ExerciseTrackingType.Reps:
                    if (dto.CompletedSets is null or <= 0 || dto.CompletedReps is null or <= 0)
                        return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = 400,
                            Message = "Completed sets and reps are required."
                        };
                    break;

                    case ExerciseTrackingType.Duration:
                    if (dto.DurationSeconds is null or <= 0) 
                       return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = 400,
                            Message = "Duration is required."
                        };
                    break;

                    case ExerciseTrackingType.RepsAndWeight:

                    if (dto.CompletedSets is null or <= 0 || dto.CompletedReps is null or <= 0 || dto.WeightKg is null or < 0) 
                        return new RequestResponse<Guid> {
                            Success = false,
                            StatusCode = 400,
                            Message = "Completed sets, reps and weight are required."
                        };
                    break;

                    default:

                    return new RequestResponse<Guid> {
                        Success = false,
                        StatusCode = 400,
                        Message = "Invalid exercise tracking type."
                    };
                }
            }

            var existingExercise = await sessionExerciseRepository.GetAll().FirstOrDefaultAsync(x =>
                    x.WorkoutSessionId == dto.WorkoutSessionId &&
                    x.WorkoutExerciseId == dto.WorkoutExerciseId &&
                    !x.IsDeleted,
                    cancellationToken);



            var isNewExercise = existingExercise == null;

            if (existingExercise == null) 
                existingExercise = new SessionExercise {
                    Id = Guid.NewGuid(),
                    WorkoutSessionId = dto.WorkoutSessionId,
                    WorkoutExerciseId = dto.WorkoutExerciseId,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };
            else 
                existingExercise.UpdatedAt = DateTime.UtcNow;
            

            existingExercise.IsSkipped = dto.IsSkipped;

            existingExercise.CompletedSets = dto.IsSkipped ? null : dto.CompletedSets;

            existingExercise.CompletedReps = dto.IsSkipped ? null : dto.CompletedReps;

            existingExercise.DurationSeconds = dto.IsSkipped ? null : dto.DurationSeconds;

            existingExercise.WeightKg = dto.IsSkipped ? null : dto.WeightKg;

            try {
                if (isNewExercise) 
                    await sessionExerciseRepository.AddAsync(existingExercise);              
                await unitOfWork.SaveChangesAsync();

            } catch (DbUpdateException ex) when (
                  ex.InnerException is SqlException sqlException &&
                  (sqlException.Number == 2601 ||
                   sqlException.Number == 2627) &&
                  sqlException.Message.Contains(
                      "IX_SessionExercises_WorkoutSessionId_WorkoutExerciseId")) {

                foreach (var entry in ex.Entries) {
                    if (ReferenceEquals(entry.Entity, existingExercise))
                        entry.State = EntityState.Detached;
                }
                return new RequestResponse<Guid> {
                    Success = false,
                    StatusCode = 409,
                    Message = "Exercise was recorded by another request. Please retry."
                };
            }

            return new RequestResponse<Guid> {
                Success = true,
                StatusCode = isNewExercise ? 201 : 200,
                Message = isNewExercise? "Session exercise recorded successfully." : "Session exercise updated successfully.",
                Data = existingExercise.Id
            };
        }
    }
}
