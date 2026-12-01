using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using FluentValidation;

namespace ClinicManagement.Api.Validators.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(r => r.FullName).NotEmpty().Length(3, 100);
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(r => r.Password).NotEmpty().MinimumLength(8);   // Identity checks digits, case, symbols
        RuleFor(r => r.Role)
            .Must(role => AppRoles.All.Contains(role))
            .WithMessage($"Role must be one of: {string.Join(", ", AppRoles.All)}.");
    }
}
