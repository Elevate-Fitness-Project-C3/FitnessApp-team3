
using FitnessApp.Authentication;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.View_and_update_fitness_profile.Orchestrators;
using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.View_and_update_fitness_profile.ViewModel;
using FitnessProfileService.Features.Shared;
using MediatR;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.View_and_update_fitness_profile.Endpoints
{
    public static class Viewandupdatefitnessprofile
    {
        public static void MapUpdateBodyMeasurement(this IEndpointRouteBuilder app)
        {
            app.MapPut("api/fitness-profile", async (ICurrentUserService currentUser,
                UpdateFitnessProfileViewModel viewModel,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var userId = currentUser.UserId;

                await mediator.Send(
                    new UpdateFitnessProfileOrchestrator(
                        userId,
                        viewModel),
                    cancellationToken);

                return Results.Ok(
                    ApiResponse.Ok(
                        null,
                        "Fitness profile updated successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Fitness Profile")
            .WithSummary("Update fitness profile")
            .RequireAuthorization();
        }
        public static void MapViewFintnessProfile(this IEndpointRouteBuilder app)
        {
            app.MapGet("api/fitness-profile", async (
                ICurrentUserService currentUser,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var userId = currentUser.UserId;

                var result = await mediator.Send(
                    new GetFitnessProfileOrchestrator(userId),
                    cancellationToken);

                return Results.Ok(
                    ApiResponse.Ok(
                        result,
                        "Fitness profile retrieved successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Fitness Profile")
            .WithSummary("Get fitness profile")
            .RequireAuthorization();


  
        }
    }
}
