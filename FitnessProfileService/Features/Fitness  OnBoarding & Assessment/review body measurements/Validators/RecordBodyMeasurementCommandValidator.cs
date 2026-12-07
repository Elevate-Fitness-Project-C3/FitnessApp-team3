using FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.command;
using FluentValidation;

namespace FitnessProfileService.Features.Fitness__OnBoarding___Assessment.review_body_measurements.Validators
{
    public class RecordBodyMeasurementCommandValidator
        : AbstractValidator<RecordBodyMeasurementCommand>
    {
        public RecordBodyMeasurementCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User ID is required.");

            RuleFor(x => x.HeightCm)
                .InclusiveBetween(50m, 300m)
                .WithMessage("Height must be between 50 and 300 cm.");

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(10m, 500m)
                .WithMessage("Weight must be between 10 and 500 kg.");
        }
    }
}