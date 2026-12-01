using ClinicManagement.Api.DTOs.Clinics;
using FluentValidation;

namespace ClinicManagement.Api.Validators.Clinics;

public class CreateClinicDtoValidator : AbstractValidator<CreateClinicDto>
{
    public CreateClinicDtoValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Specialty).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Location).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Phone)
            .NotEmpty()
            .Matches(ValidationPatterns.EgyptianPhone)
            .WithMessage("Enter a valid phone number with its area code, e.g. 0223456701.");
    }
}
