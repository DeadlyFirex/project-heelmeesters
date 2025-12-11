using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("api/patient")] // Matcht met je frontend fetch url
public class PatientController : ControllerBase
{
    private readonly PatientsDbContext _patientsDbContext;

    public PatientController(PatientsDbContext patientsDbContext)
    {
        _patientsDbContext = patientsDbContext;
    }

    // GET /api/patient
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetPatients()
    {
        // We halen alleen de nodige info op voor de dropdown
        var patients = await _patientsDbContext.Patient
            .Select(p => new
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                DateOfBirth = p.DateOfBirth
            })
            .ToListAsync();

        return Ok(patients);
    }
}