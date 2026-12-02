using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ClinicManagement.Api.Validators.Appointments;

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    private static readonly int[] AllowedDurations = [15, 30, 45, 60];

    public CreateAppointmentDtoValidator(IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(a => a.PatientId).GreaterThan(0);
        RuleFor(a => a.DoctorId).GreaterThan(0);

        RuleFor(a => a.StartTime)
            .GreaterThan(_ => DateTime.Now)
            .WithMessage(_ => localizer["StartInFuture"]);              // BR-10

        RuleFor(a => a.DurationMinutes)
            .Must(d => AllowedDurations.Contains(d))
            .WithMessage(_ => localizer["DurationAllowed"]);          // BR-11

        RuleFor(a => a.Reason).MaximumLength(250);
    }
}
