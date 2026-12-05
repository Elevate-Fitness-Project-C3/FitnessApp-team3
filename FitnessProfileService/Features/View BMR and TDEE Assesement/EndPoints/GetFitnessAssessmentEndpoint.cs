using FitnessApp.Authentication;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.Orchestrators;
using FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.ViewModels;
using Mapster;
using MediatR;

namespace FitnessProfileService.Features.View_BMR_and_TDEE_Assesement.EndPoints
{
    public static class GetFitnessAssessmentEndpoint
    {
        public static void MapGetFitnessAssessmentEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/assessmenttdee", async (
                ICurrentUserService currentUserService,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var userId = currentUserService.UserId;

                var result = await mediator.Send(
                    new GetFitnessAssessmentOrchestrator(userId),
                    cancellationToken);

                var viewModel = result.Adapt<FitnessAssessmentViewModel>();

                return Results.Ok(viewModel);
            })
            .WithName("GetFitnessAssessment")
            .WithTags("Fitness Assessment")
            .RequireAuthorization()
            .Produces<FitnessAssessmentViewModel>();
        }
    }
}
