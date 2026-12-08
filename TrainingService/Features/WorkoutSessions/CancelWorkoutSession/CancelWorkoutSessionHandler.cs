using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Domain.Enums;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.WorkoutSessions;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.WorkoutSessions.CancelWorkoutSession {

    public class CancelWorkoutSessionCommandHandler: IRequestHandler<CancelWorkoutSessionCommand,RequestResponse<WorkoutSessionDto>> {

        private readonly IGenericRepository<WorkoutSession> workoutSessionRepository;

        private readonly IUnitOfWork unitOfWork;


        public CancelWorkoutSessionCommandHandler(IGenericRepository<WorkoutSession> workoutSessionRepository,IUnitOfWork unitOfWork) {
            this.workoutSessionRepository = workoutSessionRepository;
            this.unitOfWork = unitOfWork;
        }


        public async Task<RequestResponse<WorkoutSessionDto>> Handle(CancelWorkoutSessionCommand request,CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var workoutSessionId = request.workoutSessionId;
            var userId = request.userId;



            if (workoutSessionId == Guid.Empty) 
                return new RequestResponse<WorkoutSessionDto> {
                    Success = false,
                    StatusCode = 400,
                    Message = "User ID and session ID are required."
                };


            var session = await workoutSessionRepository.GetAll().AsTracking().FirstOrDefaultAsync(x =>
                    x.Id == workoutSessionId &&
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
                    Message = "Only in-progress sessions can be canceled."
                };
            
            var now = DateTime.UtcNow;
            session.Status = WorkoutSessionStatus.Canceled;
            session.CanceledAt = now;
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
                Message = "Workout session canceled successfully.",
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