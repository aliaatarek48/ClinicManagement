using ClinicManagement.Api.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Api.Validators.Doctors;

public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
{
    public CreateDoctorDtoValidator()
    {
        RuleFor(d => d.FullName).NotEmpty().Length(3, 100);
        RuleFor(d => d.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(d => d.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianMobile)
            .WithMessage("Enter a valid Egyptian mobile number.");
        RuleFor(d => d.Title).IsInEnum();
        RuleFor(d => d.YearsOfExperience).InclusiveBetween(0, 60);
        RuleFor(d => d.ClinicId).GreaterThan(0);
    }
}
