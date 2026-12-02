using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.Features;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using ClinicManagement.Api.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.FeatureManagement.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Receptionist}")]
public class AppointmentsController(
    IAppointmentService appointmentService,
    IValidator<CreateAppointmentDto> createValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll(
        [FromQuery] AppointmentQueryParameters query, CancellationToken ct)
        => Ok(await appointmentService.SearchAsync(query, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
    {
        var appointment = await appointmentService.GetByIdAsync(id, ct);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    [HttpPost]
    [EnableRateLimiting("booking")]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct)
    {
        var result = await createValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        var appointment = await appointmentService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    // [FeatureGate]: while the flag is off this endpoint answers 404, as if it didn't exist.
    [FeatureGate(FeatureFlags.AppointmentEmails)]
    [HttpPost("{id:int}/resend-confirmation")]
    public async Task<IActionResult> ResendConfirmation(int id, CancellationToken ct)
        => await appointmentService.ResendConfirmationAsync(id, ct) ? Accepted() : NotFound();

    // Cancelling is a state change with its own rules, not a DELETE: the record stays as history.
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        => await appointmentService.CancelAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, CancellationToken ct)
        => await appointmentService.CompleteAsync(id, ct) ? NoContent() : NotFound();
}
