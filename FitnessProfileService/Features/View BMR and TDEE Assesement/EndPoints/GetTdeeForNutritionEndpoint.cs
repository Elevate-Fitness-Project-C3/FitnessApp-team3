using FitnessApp.Authentication;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.ViewModels;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.EndPoints;

public static class GetTdeeForNutritionEndpoint
{
    public static void MapGetTdeeForNutritionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/fitness-profiles/me/tdee", async (
            ICurrentUserService currentUser,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var assessment = await mediator.Send(
                new GetFitnessAssessmentOrchestrator(currentUser.UserId),
                cancellationToken);

            if (!assessment.IsAvailable ||
                assessment.TdeeCaloriesPerDay is not decimal tdee || tdee <= 0)
                return Results.UnprocessableEntity(new
                {
                    isAvailable = false,
                    reason = assessment.UnavailableReason ?? "TDEE is unavailable."
                });

            return Results.Ok(new NutritionTdeeViewModel(tdee, DateTime.UtcNow));
        })
        .WithName("GetTdeeForNutrition")
        .WithTags("Nutrition Assessment")
        .RequireAuthorization()
        .Produces<NutritionTdeeViewModel>()
        .Produces(StatusCodes.Status422UnprocessableEntity);
    }
}
