using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("api/referral")]
public class ReferralController : ControllerBase
{
    private readonly SchemaDbContext _schemaDbContext;
    
    public ReferralController(
        SchemaDbContext schemaDbContext)
    {
        _schemaDbContext = schemaDbContext;
    }

    // POST /api/referral
    /// <summary>
    /// Creates a new referral based on user input, automatically deriving required IDs.
    /// </summary>
    [HttpPost]
    // [Authorize] 
    public async Task<IActionResult> CreateReferral([FromBody] ReferralCreationRequest request)
    {
        const int temporaryGeneralPractitionerId = 1;
        
        try
        {
            var patientExists = await _schemaDbContext.Patient.AnyAsync(p => p.Id == request.PatientId.Value);
            if (!patientExists)
                return BadRequest(new { error = "Ongeldige patiënt ID geselecteerd." });
            
            var generalPractitionerId = await _schemaDbContext.Employee
                .Where(e => e.Id == temporaryGeneralPractitionerId)
                .Select(e => e.Id) 
                .FirstOrDefaultAsync();

            if (generalPractitionerId == 0) 
                return StatusCode(500, new { error = "Huisarts-ID voor verzender (ID 1) niet gevonden in database." });
            
            

                // 2. AFLEIDING: Bestaat de Treatment voor dit Specialisme?
                var treatment = await _schemaDbContext.Treatment
                    .FirstOrDefaultAsync(t => t.SpecialismId == request.SpecialismId.Value);
            
                if (treatment == null)
                    return BadRequest(new { error = "Geen geldige behandeling gevonden voor dit specialisme. Zorg dat Treatment data bestaat." });
            
            // 3. BOUW ENTITY & OPSLAAN
            var newReferral = new Referral
            {
                // Frontend data
                PatientId = request.PatientId.Value, // Gebruik .Value op nullable int
                SpecialismId = request.SpecialismId.Value,
                Description = request.Reason,
                
                // Backend afgeleide data
                GeneralPractitionerId = generalPractitionerId,
                TreatmentId = treatment.Id, 
                CreatedAt = DateTime.UtcNow
            };
            
            _schemaDbContext.Referral.Add(newReferral);
            await _schemaDbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReferralById), new { id = newReferral.Id }, new { message = "Verwijzing succesvol opgeslagen." });
        }
        catch (Exception ex)
        {
            // Vang alle crashes tijdens de opslag/validatie
            return StatusCode(501, new { error = $"CRASH DETECTED: {ex.Message}. Controleer de interne logs voor de stack trace." });
        }
    }
    
    // Nodig voor de CreatedAtAction response
    [HttpGet("{id}")]
    // [Authorize] 
    public async Task<IActionResult> GetReferralById(int id)
    {
        var referral = await _schemaDbContext.Referral.Where(r => r.Id == id).FirstOrDefaultAsync();
        if (referral == null) { return NotFound(); }
        return Ok(referral);
    }
}