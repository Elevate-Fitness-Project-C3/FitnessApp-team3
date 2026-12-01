using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.Workouts;

namespace TrainingService.Features.Workouts.GetWorkouts {
    public record GetWorkoutsQuery (RequestPaginatedDto Request) : IRequest<RequestResponse<PaginatedResult<GetWorkoutDto>>>;
}
