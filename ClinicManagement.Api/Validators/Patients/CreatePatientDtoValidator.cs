using ClinicManagement.Api.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Api.Validators.Patients;

public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientDtoValidator()
    {
        RuleFor(p => p.FullName).NotEmpty().Length(3, 100);
        RuleFor(p => p.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianMobile)
            .WithMessage("Enter a valid Egyptian mobile number.");
        RuleFor(p => p.Email)
            .EmailAddress().MaximumLength(100)
            .When(p => !string.IsNullOrWhiteSpace(p.Email));   // email is optional
        RuleFor(p => p.DateOfBirth)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date of birth can't be in the future.");
        RuleFor(p => p.Gender).IsInEnum();
    }
}
