using Asp.Versioning;
using ClinicManagement.Api.DTOs.Appointments;
using ClinicManagement.Api.DTOs.Patients;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using ClinicManagement.Api.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[Route("api/[controller]")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Receptionist}")]
public class PatientsController(
    IPatientService patientService,
    IValidator<CreatePatientDto> createValidator,
    IValidator<UpdatePatientDto> updateValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        => Ok(await patientService.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
    {
        var patient = await patientService.GetByIdAsync(id, ct);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments(int id, CancellationToken ct)
    {
        var appointments = await patientService.GetAppointmentsAsync(id, ct);
        return appointments is null ? NotFound() : Ok(appointments);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
    {
        var result = await createValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        var patient = await patientService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct)
    {
        var result = await updateValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        return await patientService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await patientService.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
