using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Validators.Doctors;

public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
{
    public CreateDoctorDtoValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(d => d.FullName).NotEmpty().Length(3, 100);
        RuleFor(d => d.FullNameAr).NotEmpty().Length(3, 100);
        RuleFor(d => d.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(d => d.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianMobile)
            .WithMessage(_ => localizer["InvalidMobile"]);
        RuleFor(d => d.Title).IsInEnum();
        RuleFor(d => d.YearsOfExperience).InclusiveBetween(0, 60);
        RuleFor(d => d.ClinicId).GreaterThan(0);
    }
}
