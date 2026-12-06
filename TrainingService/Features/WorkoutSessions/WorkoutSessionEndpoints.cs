using MediatR;
using TrainingService.Dtos.Shared;
using TrainingService.Features.WorkoutSessions.CancelWorkoutSession;
using TrainingService.Features.WorkoutSessions.FinishWorkoutSession;
using TrainingService.Features.WorkoutSessions.RecordSessionExercise;
using TrainingService.Features.WorkoutSessions.StartWorkoutSession;
using TrainingService.ViewModels.Shared;
using TrainingService.ViewModels.WorkoutSessions;

namespace TrainingService.Features.WorkoutSessions;

public static class WorkoutSessionEndpoints {

    public static IEndpointRouteBuilder MapWorkoutSessionEndpoints(this IEndpointRouteBuilder app) {

        var group = app.MapGroup("/api/workout-sessions").WithTags("WorkoutSessions");

        group.MapPost("/start", async (StartWorkoutSessionVM viewModel,ISender sender,CancellationToken cancellationToken) => {
                var dto = viewModel.ToDto();
                var command = new StartWorkoutSessionCommand(dto);
                var result = await sender.Send(command, cancellationToken);
                var mappedResult = new RequestResponse<WorkoutSessionVM> {
                    Data = result.Data?.ToVM(),
                    Success = result.Success,
                    StatusCode = result.StatusCode,
                    Message = result.Message
                };

                var response = EndpointResponse<WorkoutSessionVM>.FromResult(mappedResult);

                return Results.Json(response, statusCode: result.StatusCode);
            }).WithName("StartWorkoutSession");//.RequireAuthorization(policy => policy.RequireRole("User"));



        group.MapPut("/{sessionId:guid}/exercises/{workoutExerciseId:guid}",async (Guid sessionId,Guid workoutExerciseId,RecordSessionExerciseVM viewModel,ISender sender,CancellationToken cancellationToken) => {
                    var dto = viewModel.ToDto(sessionId,workoutExerciseId);
                    var command = new RecordSessionExerciseCommand(dto);
                    var result = await sender.Send(command,cancellationToken);
                    var response = EndpointResponse<Guid>.FromResult(result);
                    return Results.Json(response,statusCode: result.StatusCode);
                }).WithName("RecordSessionExercise"); //.RequireAuthorization(policy => policy.RequireRole("User"));



        group.MapPatch("/{sessionId:guid}/finish", async ( Guid sessionId,FinishWorkoutSessionVM viewModel,ISender sender,CancellationToken cancellationToken) => {
                var dto = viewModel.ToDto(sessionId);
                var command = new FinishWorkoutSessionCommand(dto);
                var result = await sender.Send(command,cancellationToken);
                var mappedResult = new RequestResponse<WorkoutSessionVM> {
                    Data = result.Data?.ToVM(),
                    Success = result.Success,
                    StatusCode = result.StatusCode,
                    Message = result.Message
                };
                var response = EndpointResponse<WorkoutSessionVM>.FromResult(mappedResult);
                return Results.Json(response,statusCode: result.StatusCode);

            }).WithName("FinishWorkoutSession");//.RequireAuthorization(policy => policy.RequireRole("User"));



        group.MapPatch("/{sessionId:guid}/cancel", async (Guid sessionId,CancelWorkoutSessionVM viewModel, ISender sender,CancellationToken cancellationToken) => {
                var dto = viewModel.ToDto(sessionId);
                var command = new CancelWorkoutSessionCommand(dto);
                var result = await sender.Send(command,cancellationToken);
                var mappedResult = new RequestResponse<WorkoutSessionVM> {
                    Data = result.Data?.ToVM(),
                    Success = result.Success,
                    StatusCode = result.StatusCode,
                    Message = result.Message
                };
                var response = EndpointResponse<WorkoutSessionVM>.FromResult(mappedResult);
                return Results.Json(response,statusCode: result.StatusCode);
            }).WithName("CancelWorkoutSession");//.RequireAuthorization(policy => policy.RequireRole("User"));


        return app;
    }
}