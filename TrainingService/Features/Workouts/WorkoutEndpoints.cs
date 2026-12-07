
using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.Workouts;
using TrainingService.Features.Workouts.CreateWorkout;
using TrainingService.Features.Workouts.GetWorkouts;
using TrainingService.ViewModels.Shared;
using TrainingService.ViewModels.Workouts;


namespace TrainingService.Features.Workouts;

public static class WorkoutEndpoints
{
    public static IEndpointRouteBuilder MapWorkoutEndpoints( this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/workouts").WithTags("Workouts");

        group.MapPost("/", async (CreateWorkoutVM viewModel, ISender sender, CancellationToken cancellationToken) =>
           {
            var dto = viewModel.ToDto();
            var command = new CreateWorkoutCommand(dto);
            var result = await sender.Send(command, cancellationToken);
            var response =  EndpointResponse<Guid>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        })
        .WithName("CreateWorkout").RequireAuthorization(policy => policy.RequireRole("Admin"));


        group.MapGet("/", async ([AsParameters] RequestPaginatedVM viewModel, ISender sender, CancellationToken cancellationToken) => {
            var query = new GetWorkoutsQuery(viewModel.ToDto());
            var result = await sender.Send(query, cancellationToken);
            var response = EndpointResponse<PaginatedResult<GetWorkoutDto>>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("GetAllWorkouts").RequireAuthorization(policy => policy.RequireRole("Admin"));



        return app;
    }
}
