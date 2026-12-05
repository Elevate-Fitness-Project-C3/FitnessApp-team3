using MediatR;
using System;
using System.Threading;
using TrainingService.Dtos.Shared;
using TrainingService.Dtos.TrainingPrograms;
using TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram;
using TrainingService.Features.TrainingPrograms.BrowsePublishedPrograms;
using TrainingService.Features.TrainingPrograms.CheckProgramPublishReadiness;
using TrainingService.Features.TrainingPrograms.CreateTrainingProgram;
using TrainingService.Features.TrainingPrograms.GetActiveProgramSchedule;
using TrainingService.Features.TrainingPrograms.GetPublishedProgramDetails;
using TrainingService.Features.TrainingPrograms.GetTrainingProgramById;
using TrainingService.Features.TrainingPrograms.GetTrainingPrograms;
using TrainingService.Features.TrainingPrograms.PublishTrainingProgram;
using TrainingService.ViewModels.Shared;
using TrainingService.ViewModels.TrainingProgram;
using TrainingService.ViewModels.TrainingProgram.ActiveProgram;

namespace TrainingService.Features.TrainingPrograms;

public static class TrainingProgramEndpoints {

    public static IEndpointRouteBuilder MapTrainingProgramEndpoints(this IEndpointRouteBuilder app) {

        var group = app.MapGroup("/api/training-programs").WithTags("TrainingPrograms");



        group.MapPost("/", async (CreateTrainingProgramVM viewModel, ISender sender, CancellationToken cancellationToken) => {
            var dto = viewModel.ToDto();
            var command = new GetTrainingProgramCommand(dto);
            var result = await sender.Send(command, cancellationToken);
            var response = EndpointResponse<Guid>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("CreateTrainingProgram");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapGet("/", async ([AsParameters] RequestPaginatedVM viewModel, ISender sender, CancellationToken cancellationToken) => {
            var query = new GetTrainingProgramQuery(viewModel.ToDto());
            var result = await sender.Send(query, cancellationToken);
            var response = EndpointResponse<PaginatedResult<GetTrainingProgramDto>>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("GetAllTrainingPrograms");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapGet("/catalog", async ([AsParameters] RequestPaginatedVM viewModel, ISender sender, CancellationToken cancellationToken) => {
            var query = new BrowsePublishedProgramsQuery(viewModel.ToDto());
            var result = await sender.Send(query, cancellationToken);
            var response = EndpointResponse<PaginatedResult<GetTrainingProgramDto>>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("Catalog");//.RequireAuthorization(policy => policy.RequireRole("User"));



        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) => {
            var query = new GetTrainingProgramByIdQuery(id);
            var result = await sender.Send(query, cancellationToken);
            var response = EndpointResponse<GetTrainingProgramDto>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("GetTrainingProgramById");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapGet("/{programId:guid}/publish-readiness", async (Guid programId, ISender sender, CancellationToken cancellationToken) => {
            var result = await sender.Send(new CheckProgramPublishReadinessQuery(programId), cancellationToken);
            var mappedResult = new RequestResponse<ProgramPublishReadinessVM> {
                Data = result.Data?.ToVM(),
                Success = result.Success,
                StatusCode = result.StatusCode,
                Message = result.Message
            };

            var response = EndpointResponse<ProgramPublishReadinessVM>.FromResult(mappedResult);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("CheckProgramPublishReadiness");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapGet("/{programId:guid}/published-details", async (Guid programId, ISender sender, CancellationToken cancellationToken) => {
            var result = await sender.Send(new GetPublishedProgramDetailsQuery(programId), cancellationToken);
            var mappedResult = new RequestResponse<PublishedProgramDetailsVM> {
                Data = result.Data?.ToVM(),
                Success = result.Success,
                StatusCode = result.StatusCode,
                Message = result.Message
            };
            var response = EndpointResponse<PublishedProgramDetailsVM>.FromResult(mappedResult);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("GetPublishedProgramDetails");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapPatch("/{programId:guid}/publish", async (Guid programId, ISender sender, CancellationToken cancellationToken) => {
            var command = new PublishTrainingProgramOrchestrator(programId);
            var result = await sender.Send(command, cancellationToken);
            var response = EndpointResponse<Guid>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("PublishTrainingProgram");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapPatch("/{programId:guid}/archive", async (Guid programId, ISender sender, CancellationToken cancellationToken) => {
            var command = new ArchiveTrainingProgramOrchestrator(programId);
            var result = await sender.Send(command, cancellationToken);
            var response = EndpointResponse<Guid>.FromResult(result);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("ArchiveTrainingProgram");//.RequireAuthorization(policy => policy.RequireRole("Admin"));



        group.MapGet("/active/schedule", async (Guid userId, ISender sender, CancellationToken cancellationToken) => {
            var query = new GetActiveProgramScheduleQuery(userId);
            var result = await sender.Send(query, cancellationToken);
            var mappedResult = new RequestResponse<ActiveProgramScheduleVM> {
                Data = result.Data?.ToVM(),
                Success = result.Success,
                StatusCode = result.StatusCode,
                Message = result.Message
            };
            var response = EndpointResponse<ActiveProgramScheduleVM>.FromResult(mappedResult);
            return Results.Json(response, statusCode: result.StatusCode);
        }).WithName("GetActiveProgramSchedule");//.RequireAuthorization(policy => policy.RequireRole("User"));


        return app;
    }
}