using FluentValidation;
using EKiosk.Application.DTOs.Hazard;

namespace EKiosk.Application.Validators.Hazard;

public class ReportHazardRequestValidator : AbstractValidator<ReportHazardRequest>
{
    public ReportHazardRequestValidator()
    {
        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required.")
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(1000);

        RuleFor(x => x.Severity)
            .NotEmpty().WithMessage("Severity is required.")
            .MaximumLength(20);
    }
}
