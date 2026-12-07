using FitnessApp.Authentication;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Queries;
using FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.ViewModels;
using FitnessProfileService.Features.Shared;
using MediatR;

namespace FitnessProfileService.Features.OnBoarding.CompeleteOnBoarding.Endpoints
{
    public static class GetUserPrimaryGoalEndpoint
    {
        public static void MapUserPrimaryGoal(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/goal", async (
                IMediator mediator,ICurrentUserService currentUser ,
                CancellationToken cancellationToken) =>
            {
                var userId = currentUser.UserId;

                var result = await mediator.Send(
                    new GetUserPrimaryGoalQuery(userId),
                    cancellationToken);

                var viewModel = new UserPrimaryGoalViewModel
                {
                    UserId = userId,
                    PrimaryGoal = result
                };

                return Results.Ok(
                    ApiResponse.Ok(
                        viewModel,
                        "User primary goal retrieved successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Fitness Profile")
            .WithSummary("Get current user's primary goal").RequireAuthorization();
        }
    }
}