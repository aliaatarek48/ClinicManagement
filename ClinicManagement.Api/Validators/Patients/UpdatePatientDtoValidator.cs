using ClinicManagement.Api.DTOs.Patients;
using ClinicManagement.Api.Localization;
using ClinicManagement.Api.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Validators.Patients;

public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
{
    public UpdatePatientDtoValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(p => p.FullName).NotEmpty().Length(3, 100);
        RuleFor(p => p.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianMobile)
            .WithMessage(_ => localizer["InvalidMobile"]);
        RuleFor(p => p.Email)
            .EmailAddress().MaximumLength(100)
            .When(p => !string.IsNullOrWhiteSpace(p.Email));   // email is optional
        RuleFor(p => p.DateOfBirth)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage(_ => localizer["DateOfBirthFuture"]);
        RuleFor(p => p.Gender).IsInEnum();
        RuleFor(p => p.PreferredLanguage)
            .Must(lang => SupportedCultures.All.Contains(lang))
            .WithMessage(_ => localizer["InvalidLanguage"]);
    }
}
