using ClinicManagement.Api.DTOs.Auth;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Validators.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(r => r.FullName).NotEmpty().Length(3, 100);
        RuleFor(r => r.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(r => r.Password).NotEmpty().MinimumLength(8);   // Identity checks digits, case, symbols
        RuleFor(r => r.Role)
            .Must(role => AppRoles.All.Contains(role))
            .WithMessage(_ => localizer["InvalidRole", string.Join(", ", AppRoles.All)]);
    }
}
