using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("referral")]
public class ReferralController : ControllerBase
{
    private readonly SchemaDbContext _context;
    

    public ReferralController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // POST /referral/create
    /// <summary>
    /// Creates a new referral and saves it to the database.
    /// </summary>
    ///  <param name="dto">
    /// Object of Class <see cref="CreateReferralForm"/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 </item>
    ///   </list>
    /// </returns>
    [HttpPost]
    [Route("create")]
    [Authorize] 
    public async Task<IActionResult> CreateReferral([FromBody] CreateReferralForm dto)
    {
        // Find existing patient
        var patient = await _context.Patient.FirstOrDefaultAsync(e =>
            e.Id == dto.PatientId);

        if (patient == null)
            return BadRequest(new { error = "Invalid patient selected." });

        // Find general practitioner from patient
        var generalPractitionerId = patient.GeneralPractitionerId;

        if (generalPractitionerId == 0) 
        if (generalPractitionerId == 0)
            return StatusCode(500, new { error = "Invalid general practitioner selected." });

        // Find existing treatment
        var treatment = await _context.Treatment
            .FirstOrDefaultAsync(t => t.Id == dto.TreatmentId);
            
        if (treatment == null)
            return BadRequest(new { error = "Invalid treatment selected." });
         

        if (treatment == null)
            return BadRequest(new { error = "Invalid treatment selected." });

        var referral = new Referral
        {
            PatientId = patient.Id,
            Description = dto.Description,
            GeneralPractitionerId = generalPractitionerId,
            TreatmentId = treatment.Id, 
            TreatmentId = treatment.Id,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            // Add referral to db
            _context.Referral.Add(referral);
            await _context.SaveChangesAsync();
        }

        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to save the referral." });
        }
        return Ok();
    }


    // GET /referral/all
    /// <summary>
    /// Fetches all referrals.
    /// </summary>
    ///  <param name="dto">
    /// Object of Class <see cref="ReferralFetchResponse"/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="ReferralFetchResponse"/>]</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetReferrals()
    {
        return Ok(await _context.Referral
            .Select(r => new ReferralFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                PatientId = r.PatientId,
                GeneralPractitionerId = r.GeneralPractitionerId,
                TreatmentId = r.TreatmentId,
                SpecialismId = r.Treatment!.SpecialismId
            }).ToListAsync());
    }

    // GET /referral/id
    /// <summary>
    /// Fetches referral by id.
    /// </summary>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize] 
    public async Task<IActionResult> GetReferralById([FromRoute] int id)
    {
        var referral = await _context.Referral
           .Where(r => r.Id == id)
           .Select(r => new ReferralFetchResponse
           {
               Id = r.Id,
               Description = r.Description,
               CreatedAt = r.CreatedAt,
               PatientId = r.PatientId,
               GeneralPractitionerId = r.GeneralPractitionerId,
               TreatmentId = r.TreatmentId,
               SpecialismId = r.Treatment!.SpecialismId
           }).FirstOrDefaultAsync();

        if (referral == null)
        {
            return NotFound(new { Message = $"Referral with ID {id} not found." });
        }

        return Ok(referral);
    }
}