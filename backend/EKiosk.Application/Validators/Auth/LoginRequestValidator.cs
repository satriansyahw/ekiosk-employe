using FluentValidation;
using EKiosk.Application.DTOs.Auth;

namespace EKiosk.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Nik)
            .NotEmpty().WithMessage("Employee ID (NIK) is required.")
            .MaximumLength(20).WithMessage("NIK cannot exceed 20 characters.");

        RuleFor(x => x.Pin)
            .NotEmpty().WithMessage("PIN is required.")
            .Length(6).WithMessage("PIN must be exactly 6 digits.")
            .Matches(@"^[0-9]+$").WithMessage("PIN must contain only numbers.");
    }
}
