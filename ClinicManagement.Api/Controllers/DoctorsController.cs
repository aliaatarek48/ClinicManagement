using Asp.Versioning;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators;
using FluentValidation;
using ClinicManagement.Api.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[ApiVersion("1.0", Deprecated = true)]   // v2 exists; v1 still works and warns clients
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]   // writes: Admin only
public class DoctorsController(
    IDoctorService doctorService,
    IValidator<CreateDoctorDto> createValidator,
    IValidator<UpdateDoctorDto> updateValidator) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        => Ok(await doctorService.GetAllAsync(ct));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
    {
        var doctor = await doctorService.GetByIdAsync(id, ct);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
    {
        var result = await createValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        var doctor = await doctorService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
    {
        var result = await updateValidator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return ValidationProblem(result.ToModelState());

        return await doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
