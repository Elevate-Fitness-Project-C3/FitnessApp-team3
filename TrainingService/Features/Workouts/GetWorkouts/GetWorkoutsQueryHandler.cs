using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Domain.Entities;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.Workouts;
using TrainingService.Infrastructure.DataAccess;

namespace TrainingService.Features.Workouts.GetWorkouts {
    public class GetWorkoutsQueryHandler: IRequestHandler<GetWorkoutsQuery, RequestResponse<PaginatedResult<GetWorkoutDto>>> {


        private readonly IGenericRepository<Workout> workoutRepository;

        public GetWorkoutsQueryHandler(IGenericRepository<Workout> workoutRepository) {

            this.workoutRepository = workoutRepository;
        }

        public async Task<RequestResponse<PaginatedResult<GetWorkoutDto>>> Handle(GetWorkoutsQuery request,CancellationToken cancellationToken) {

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.Request == null)
                return new RequestResponse<PaginatedResult<GetWorkoutDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Request DTO cannot be null."
                };


            if (request.Request.PageIndex < 1 || request.Request.PageSize is < 1 or > 100 ||
                ((long)request.Request.PageIndex - 1) * request.Request.PageSize > int.MaxValue) 
                return new RequestResponse<PaginatedResult<GetWorkoutDto>> {
                    Success = false,
                    StatusCode = 400,
                    Message = "Invalid pagination parameters."
                };
            
            var workouts = workoutRepository
                .GetAll()
                .AsNoTracking()
                .Where(w => !w.IsDeleted);


            var totalCount = await workouts.CountAsync(cancellationToken);


            if(totalCount == 0 )
                return new RequestResponse<PaginatedResult<GetWorkoutDto>> {
                    Success = false,
                    StatusCode = 404,
                    Message = "No workouts found."
                };

            var items = await workouts
                .OrderByDescending(w => w.CreatedAt)
                .ThenBy(w => w.Id)
                .Skip((request.Request.PageIndex - 1) * request.Request.PageSize)
                .Take(request.Request.PageSize)
                .Select(w => new GetWorkoutDto {
                    Id = w.Id,
                    Title = w.Title,
                    Difficulty = w.Difficulty,
                    EstimatedDurationMinutes = w.EstimatedDurationMinutes
                })
                .ToListAsync(cancellationToken);


            var result = PaginatedResult<GetWorkoutDto>.Create(
                items,
                totalCount,
                request.Request.PageIndex,
                request.Request.PageSize);

            return new RequestResponse<PaginatedResult<GetWorkoutDto>> {
                Data = result,
                StatusCode = 200,
                Success = true,
                Message = $"Workouts retrieved successfully. Total count: {totalCount}."
            };
        }
    }
}