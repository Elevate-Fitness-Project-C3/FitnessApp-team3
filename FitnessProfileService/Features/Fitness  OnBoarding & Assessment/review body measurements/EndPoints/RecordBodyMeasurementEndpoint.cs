using FitnessApp.Authentication;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command;
using FitnessProfileService.Features.Shared;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.EndPoints
{
    public static class RecordBodyMeasurementEndpoint
    {
        public static void MapRecordBodyMeasurement(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/body-measurements", async (
                RecordBodyMeasurementViewModel request,
                IMediator mediator, ICurrentUserService currentUser,
                CancellationToken cancellationToken) =>
            {
                await mediator.Send(new RecordBodyMeasurementCommand(
                    currentUser.UserId,
                    request.HeightCm,
                    request.WeightKg), cancellationToken);

                return Results.Ok(
                    ApiResponse.Ok(
                        null,
                        "Body measurement recorded successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Body Measurements")
            .WithSummary("Record a new body measurement").RequireAuthorization()
            ;
        }
    }
}