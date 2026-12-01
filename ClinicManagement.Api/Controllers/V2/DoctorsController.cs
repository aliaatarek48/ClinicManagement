using Asp.Versioning;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers.V2;

// Same route as v1; clients ask for it with ?api-version=2.0
[ApiController]
[ApiVersion("2.0")]
[Route("api/doctors")]
public class DoctorsController(IDoctorService doctorService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorV2Dto>>> GetAll(CancellationToken ct)
        => Ok(await doctorService.GetAllV2Async(ct));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorV2Dto>> GetById(int id, CancellationToken ct)
    {
        var doctor = await doctorService.GetByIdV2Async(id, ct);
        return doctor is null ? NotFound() : Ok(doctor);
    }
}
