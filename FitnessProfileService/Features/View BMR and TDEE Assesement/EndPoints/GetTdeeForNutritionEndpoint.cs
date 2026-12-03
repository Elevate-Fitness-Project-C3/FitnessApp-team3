using FitnessApp.Authentication;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.ViewModels;
using Mapster;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.EndPoints
{
    public static class GetTdeeForNutritionEndpoint
    {
        public static void MapGetTdeeForNutritionEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/assessment/nutrition", async (
                ICurrentUserService CurrentUserService,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var userId =CurrentUserService.UserId;

                var result = await mediator.Send(
                    new GetTdeeForNutritionOrchestrator(userId),
                    cancellationToken);

                var viewModel = result.Adapt<NutritionTdeeViewModel>();

                return Results.Ok(viewModel);
            })
            .WithName("GetTdeeForNutrition")
            .WithTags("Nutrition Assessment").RequireAuthorization()
            .Produces<NutritionTdeeViewModel>();
        }
    }
}
