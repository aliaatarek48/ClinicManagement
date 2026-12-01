using Asp.Versioning;
using ClinicManagement.Api.DTOs.Patients;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/patients")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Receptionist}")]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientV2Dto>>> GetAll(CancellationToken ct)
        => Ok(await patientService.GetAllV2Async(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientV2Dto>> GetById(int id, CancellationToken ct)
    {
        var patient = await patientService.GetByIdV2Async(id, ct);
        return patient is null ? NotFound() : Ok(patient);
    }
}
