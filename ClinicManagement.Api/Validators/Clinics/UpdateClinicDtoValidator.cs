using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Validators.Clinics;

public class UpdateClinicDtoValidator : AbstractValidator<UpdateClinicDto>
{
    // Built-in messages ("must not be empty") are translated by FluentValidation itself;
    // our own messages come from the .resx files.
    public UpdateClinicDtoValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
        RuleFor(c => c.NameAr).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Specialty).NotEmpty().MaximumLength(100);
        RuleFor(c => c.SpecialtyAr).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Location).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianPhone)
            .WithMessage(_ => localizer["InvalidLandline"]);
    }
}
