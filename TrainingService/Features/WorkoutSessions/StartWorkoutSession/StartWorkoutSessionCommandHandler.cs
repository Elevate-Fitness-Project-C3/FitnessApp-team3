using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.WorkoutSessions.StartWorkoutSession {
    public class StartWorkoutSessionCommandHandler : IRequestHandler<StartWorkoutSessionCommand, RequestResponse<WorkoutSessionDto>> {

        private readonly IGenericRepository<UserTrainingProgram> userTrainingProgramRepository;

        private readonly IGenericRepository<ProgramWorkout> programWorkoutRepository;

        private readonly IGenericRepository<WorkoutSession> workoutSessionRepository;

        private readonly IUnitOfWork unitOfWork;


        public StartWorkoutSessionCommandHandler(IGenericRepository<UserTrainingProgram> userTrainingProgramRepository,
            IGenericRepository<ProgramWorkout> programWorkoutRepository,
            IGenericRepository<WorkoutSession> workoutSessionRepository,
            IUnitOfWork unitOfWork) {

            this.userTrainingProgramRepository = userTrainingProgramRepository;
            this.programWorkoutRepository = programWorkoutRepository;
            this.workoutSessionRepository = workoutSessionRepository;
            this.unitOfWork = unitOfWork;

        }
        public async Task<RequestResponse<WorkoutSessionDto>> Handle(StartWorkoutSessionCommand request, CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if(request.Dto == null)
                throw new ArgumentNullException(nameof(request.Dto));

            var dto = request.Dto;

            if (dto.UserId == Guid.Empty)
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "User ID cannot be empty."
                };

            if (dto.ProgramWorkoutId == Guid.Empty)
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Program workout ID cannot be empty."
                };



            var activeAttempt = await userTrainingProgramRepository.GetAll().AsNoTracking()
                .Where(x =>
                    x.UserId == dto.UserId &&
                    x.Status == UserTrainingProgramStatus.Active &&
                    !x.IsDeleted).Select(x => new {
                    x.Id,
                    x.TrainingProgramId
                })
                .FirstOrDefaultAsync(cancellationToken);



            if (activeAttempt == null)
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "No active training program found."
                };


            var isValidSlot = await programWorkoutRepository.GetAll().AsNoTracking()
                .AnyAsync(x =>
                    x.Id == dto.ProgramWorkoutId &&
                    x.TrainingProgramId == activeAttempt.TrainingProgramId &&
                    !x.IsDeleted,
                    cancellationToken);


            if (!isValidSlot)
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 404,
                    Message = "Workout slot not found in the active program."
                };


            var existingSession = await workoutSessionRepository.GetAll().AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.UserId == dto.UserId &&
                    x.Status == WorkoutSessionStatus.InProgress &&
                    !x.IsDeleted,
                    cancellationToken);


            if (existingSession != null) {
                if (existingSession.ProgramWorkoutId == dto.ProgramWorkoutId &&
                    existingSession.UserTrainingProgramId == activeAttempt.Id) {
                    return new RequestResponse<WorkoutSessionDto> {
                        Success = true,
                        StatusCode = 200,
                        Message = "Existing workout session retrieved.",
                        Data = new WorkoutSessionDto {
                            Id = existingSession.Id,
                            UserId = existingSession.UserId,
                            UserTrainingProgramId = existingSession.UserTrainingProgramId,
                            ProgramWorkoutId = existingSession.ProgramWorkoutId,
                            Status = existingSession.Status,
                            StartedAt = existingSession.StartedAt,
                            CompletedAt = existingSession.CompletedAt,
                            CanceledAt = existingSession.CanceledAt
                        }
                    };
                }
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 409,
                    Message = "User already has an in-progress workout session."
                };
            }


            var session = new WorkoutSession {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                UserTrainingProgramId = activeAttempt.Id,
                ProgramWorkoutId = dto.ProgramWorkoutId,
                Status = WorkoutSessionStatus.InProgress,
                StartedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            try {

                await workoutSessionRepository.AddAsync(session);

                await unitOfWork.SaveChangesAsync();

            } catch (DbUpdateException ex) when (
                  ex.InnerException is SqlException sqlException &&
                  (sqlException.Number == 2601 ||
                   sqlException.Number == 2627) &&
                  sqlException.Message.Contains(
                      "UX_WorkoutSessions_UserId_InProgress")) {

                foreach (var entry in ex.Entries) {
                    if (ReferenceEquals(entry.Entity, session))
                        entry.State = EntityState.Detached;
                }

                var concurrentSession = await workoutSessionRepository.GetAll().AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.UserId == dto.UserId &&
                        x.Status == WorkoutSessionStatus.InProgress &&
                        !x.IsDeleted,
                        cancellationToken);

                if (concurrentSession != null &&
                    concurrentSession.ProgramWorkoutId == dto.ProgramWorkoutId &&
                    concurrentSession.UserTrainingProgramId == activeAttempt.Id) {

                    return new RequestResponse<WorkoutSessionDto> {
                        Success = true,
                        StatusCode = 200,
                        Message = "Existing workout session retrieved.",

                        Data = new WorkoutSessionDto {
                            Id = concurrentSession.Id,
                            UserId = concurrentSession.UserId,
                            UserTrainingProgramId =
                            concurrentSession.UserTrainingProgramId,
                            ProgramWorkoutId =
                            concurrentSession.ProgramWorkoutId,
                            Status = concurrentSession.Status,
                            StartedAt = concurrentSession.StartedAt,
                            CompletedAt = concurrentSession.CompletedAt,
                            CanceledAt = concurrentSession.CanceledAt
                        }
                    };
                }

                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 409,
                    Message = "A concurrent workout session conflict occurred."
                };
            }

            return new RequestResponse<WorkoutSessionDto> {
                Success = true,
                StatusCode = 201,
                Message = "Workout session started successfully.",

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
