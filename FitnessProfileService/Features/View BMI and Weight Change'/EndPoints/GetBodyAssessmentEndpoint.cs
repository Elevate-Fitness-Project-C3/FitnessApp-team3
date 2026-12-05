using FitnessApp.Authentication;
using FitnessProfileService.Features.Shared;
using FitnessProfileService.Features.View_BMI_and_Weight_Change_.Orchestrators;
using MediatR;

namespace FitnessProfileService.Features.View_BMI_and_Weight_Change_.EndPoints
{
    public static class GetBodyAssessmentEndpoint
    {
        public static void MapGetBodyAssessmentEndpoint(
            this IEndpointRouteBuilder app)
        {
            app.MapGet("api/fitness-profile/body-assessment", async (
                ICurrentUserService currentUser,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var userId = currentUser.UserId;

                var orchestrator = new GetBodyAssessmentOrchestrator(userId);

                var result = await mediator.Send(
                    orchestrator,
                    cancellationToken);

                return Results.Ok(
                    ApiResponse.Ok(
                        result,
                        "Body assessment retrieved successfully",
                        StatusCodes.Status200OK));
            })
            .WithTags("Body Assessment")
            .WithSummary("Get BMI and weight change")
            .WithDescription("BMI is a screening estimate, not a diagnosis or a measure of training experience.")
            .RequireAuthorization();
        }
    }
}
