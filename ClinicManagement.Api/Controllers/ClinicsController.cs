using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using ClinicManagement.Api.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]   // writes: Admin only
public class ClinicsController(
    IClinicService clinicService,
    IDoctorService doctorService,
    IValidator<CreateClinicDto> createValidator,
    IValidator<UpdateClinicDto> updateValidator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        => Ok(await clinicService.GetAllAsync(ct));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
    {
        var clinic = await clinicService.GetByIdAsync(id, ct);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    // The URL starts with the clinic, so this action lives here.
    [AllowAnonymous]
    [HttpGet("{id:int}/doctors")]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetDoctors(int id, CancellationToken ct)
    {
        var doctors = await doctorService.GetByClinicAsync(id, ct);
        return doctors is null ? NotFound() : Ok(doctors);
    }

    [HttpPost]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
    {
        var result = await createValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        var clinic = await clinicService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
    {
        var result = await updateValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        return await clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    // PATCH: we change one field of the clinic, not the whole resource.
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
        => await clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
