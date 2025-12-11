using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models; // Waar je 'Referral' entity staat
using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("api/referral")]
public class ReferralController : ControllerBase
{
    private readonly PatientsDbContext _patientsDbContext;
    private readonly EmployeesDbContext _employeesDbContext;

    public ReferralController(
        PatientsDbContext patientsDbContext, 
        EmployeesDbContext employeesDbContext)
    {
        _patientsDbContext = patientsDbContext;
        _employeesDbContext = employeesDbContext;
    }

    // POST /api/referral
    [HttpPost]
    // [Authorize] // Zet dit aan als je wilt dat alleen ingelogde users dit mogen
    public async Task<IActionResult> Create([FromBody] ReferralDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // 1. Validatie: Bestaat de patiënt?
        var patientExists = await _patientsDbContext.Patient.AnyAsync(p => p.Id == dto.PatientId);
        if (!patientExists)
            return BadRequest(new { error = "Patiënt niet gevonden." });

        // 2. Validatie: Bestaat de medewerker?
        var employeeExists = await _employeesDbContext.Employee.AnyAsync(e => e.Id == dto.SpecialismId);
        if (!employeeExists)
            return BadRequest(new { error = "Specialist/Medewerker niet gevonden." });

        // 3. Aanmaken Entity
        // Let op: Zorg dat je Referral class in je PatientsDbContext (DbSet<Referral>) zit
        var referral = new Referral
        {
            PatientId = dto.PatientId,
            SpecialismId = dto.SpecialismId, 
            TreatmentId = dto.TreatmentId,
            GeneralPractitionerId =  dto.GeneralPractitionerId,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            
        };

        try
        {
            _patientsDbContext.Referrals.Add(referral);
            await _patientsDbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Log de error eventueel hier
            return StatusCode(500, new { error = "Fout bij opslaan in database.", details = ex.Message });
        }

        return Ok(new { message = "Verwijzing succesvol aangemaakt!" });
    }

    // GET /api/referral (Optioneel: om lijstjes te tonen)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        // Omdat data verspreid is over 2 databases, is een 'Include' (Join) lastig.
        // We halen de referrals op en moeten handmatig de namen erbij zoeken, 
        // OF we sturen alleen de IDs terug en laten de frontend de namen matchen.
        
        var referrals = await _patientsDbContext.Referrals
            .Select(r => new 
            {
                r.Id,
                r.Description,
                r.PatientId,
                r.SpecialismId,
                r.GeneralPractitionerId,
                r.TreatmentId,
                r.CreatedAt
            })
            .ToListAsync();

        return Ok(referrals);
    }
}