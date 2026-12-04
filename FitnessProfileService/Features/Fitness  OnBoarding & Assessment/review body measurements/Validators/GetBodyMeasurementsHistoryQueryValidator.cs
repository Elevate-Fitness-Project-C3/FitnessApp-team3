using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Queries;
using FluentValidation;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Validators;

public sealed class GetBodyMeasurementsHistoryQueryValidator
    : AbstractValidator<GetBodyMeasurementsHistoryQuery>
{
    public GetBodyMeasurementsHistoryQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x)
            .Must(x => ((long)x.PageIndex - 1) * x.PageSize <= int.MaxValue)
            .WithMessage("The requested page offset is too large.");
    }
}
