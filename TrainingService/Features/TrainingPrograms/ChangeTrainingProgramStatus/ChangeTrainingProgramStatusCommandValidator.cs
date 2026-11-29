using FluentValidation;
using TrainingService.Features.TrainingPrograms.ArchiveTrainingProgram;
using TrainingService.Domain.Enums;

namespace TrainingService.Features.TrainingPrograms.ChangeTrainingProgramStatus {
    public class ChangeTrainingProgramStatusCommandValidator : AbstractValidator<ChangeTrainingProgramStatusCommand> {

        public ChangeTrainingProgramStatusCommandValidator() {

            RuleFor(x => x.TrainingProgramId)
           .NotEmpty()
           .WithMessage("Program id is required.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .Must(status =>
                    status == TrainingProgramStatus.Published ||
                    status == TrainingProgramStatus.Archived)
                .WithMessage("Invalid target status.");
        }
    }
}
