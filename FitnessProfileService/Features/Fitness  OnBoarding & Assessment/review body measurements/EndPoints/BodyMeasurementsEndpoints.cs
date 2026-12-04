using FitnessApp.Authentication;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries;
using FitnessProfileService.Features.Shared;
using Mapster;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.EndPoints
{
    public static class BodyMeasurementsEndpoints
    {
        public static void MapBodyMeasurements(this IEndpointRouteBuilder app)
        {
            app.MapGet("api/body-measurements/latest", async (
                IMediator mediator, ICurrentUserService currentuserService,
                CancellationToken cancellationToken) =>
            {
                var userId = currentuserService.UserId;

                var result = await mediator.Send(
                    new GetLatestBodyMeasurementQuery(userId),
                    cancellationToken);

                return Results.Ok(
                    ApiResponse.Ok(
                        result,
                        "Latest body measurement retrieved successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Body Measurements")
            .WithSummary("Get latest body measurement").RequireAuthorization();

            app.MapGet("/api/body-measurements/history", async (
                IMediator mediator,
                ICurrentUserService currentUserService,
                int pageIndex = 1,
                int pageSize = 10,
                CancellationToken cancellationToken = default) =>
            {
                var userId = currentUserService.UserId;

                var result = await mediator.Send(
                    new GetBodyMeasurementsHistoryQuery(userId, pageIndex, pageSize),
                    cancellationToken);

                var viewModel = result.Adapt<BodyMeasurementHistoryViewModel>();

                return Results.Ok(
                    ApiResponse.Ok(
                        viewModel,
                        "Body measurements history retrieved successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Body Measurements")
            .WithSummary("Get body measurements history")
            .RequireAuthorization();
        }
    }
}
