using ClinicManagement.Api.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagement.Api.Validators.Appointments;

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    private static readonly int[] AllowedDurations = [15, 30, 45, 60];

    public CreateAppointmentDtoValidator()
    {
        RuleFor(a => a.PatientId).GreaterThan(0);
        RuleFor(a => a.DoctorId).GreaterThan(0);

        RuleFor(a => a.StartTime)
            .GreaterThan(_ => DateTime.Now)
            .WithMessage("The appointment must start in the future.");              // BR-10

        RuleFor(a => a.DurationMinutes)
            .Must(d => AllowedDurations.Contains(d))
            .WithMessage("The duration must be 15, 30, 45 or 60 minutes.");          // BR-11

        RuleFor(a => a.Reason).MaximumLength(250);
    }
}
