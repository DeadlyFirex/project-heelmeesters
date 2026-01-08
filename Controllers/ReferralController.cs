using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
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
    /// Object of Class <see cref="ReferralCreateForm"/>
    /// </param>
    /// <returns>
    /// <list type="bullet">
    ///   <item> HTTP 201 with <see cref="ReferralFetchResponse"/> </item>
    /// </list>
    /// </returns>
    [HttpPost]
    [Route("create")]
    [Authorize] 
    public async Task<ActionResult<ReferralFetchResponse>> CreateReferral([FromBody] ReferralCreateForm dto)
    {
        // Find existing patient
        var patient = await _context.Patient.FirstOrDefaultAsync(e =>
            e.Id == dto.PatientId);
        if (patient == null)
            return BadRequest(new { error = "Invalid patient selected." });

        // Find general practitioner from patient
        var generalPractitionerId = patient.GeneralPractitionerId;
        if (generalPractitionerId == 0)
            return BadRequest(new { error = "Invalid GeneralPractitioner selected." });

        // Find existing treatment
        var treatment = await _context.Treatment
            .FirstOrDefaultAsync(t => t.Id == dto.TreatmentId);
        if (treatment == null)
            return BadRequest(new { error = "Invalid treatment selected." });

        var referral = new Referral
        {
            PatientId = patient.Id,
            Description = dto.Description,
            GeneralPractitionerId = generalPractitionerId,
            TreatmentId = treatment.Id,
            CreatedAt = DateTime.UtcNow
        };

        try 
        {
            _context.Referral.Add(referral);
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = "Internal server error during attempt to save the referral." });
        }
        
        return Created($"/referral/{referral.Id}", new ReferralFetchResponse
        {
            Id = 0,
            Description = referral.Description,
            CreatedAt = referral.CreatedAt,
            PatientId = referral.PatientId,
            GeneralPractitionerId = referral.GeneralPractitionerId,
            TreatmentId = referral.TreatmentId,
            SpecialismId = treatment.SpecialismId,
            AppointmentId = referral.Appointment != null ? referral.Appointment.Id : null
        });
    }
    
    // GET /referral/{id}
    /// <summary>
    /// Fetches a single referral by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Referral to Fetch, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="ReferralFetchResponse"/>] </item>
    ///   <item> HTTP 404 if Referral with Id not found </item>
    /// </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize] 
    public async Task<ActionResult<ReferralFetchResponse>> GetReferralById([FromRoute] int id)
    {
        var referral = await _context.Referral
            .Include(a => a.Appointment)
            .Where(r => r.Id == id)
            .Select(r => new ReferralFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                PatientId = r.PatientId,
                GeneralPractitionerId = r.GeneralPractitionerId,
                TreatmentId = r.TreatmentId,
                SpecialismId = r.Treatment!.SpecialismId,
                AppointmentId = r.Appointment != null ? r.Appointment.Id : null
            }).FirstOrDefaultAsync();

        if (referral == null)
        {
            return NotFound(new { Message = $"Referral with ID {id} not found." });
        }

        return Ok(referral);
    }

    // GET /referral/all
    /// <summary>
    /// Fetches all referrals.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="ReferralFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetReferrals()
    {
        return Ok(await _context.Referral
            .Include(r => r.Appointment)
            .Select(r => new ReferralFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                PatientId = r.PatientId,
                GeneralPractitionerId = r.GeneralPractitionerId,
                TreatmentId = r.TreatmentId,
                SpecialismId = r.Treatment!.SpecialismId,
                AppointmentId = r.Appointment != null ? r.Appointment.Id : null
            }).ToListAsync());
    }
    
    // GET /referral/own
    /// <summary>
    /// Fetches the current referrals for a patient/gp.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="ReferralFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetReferralOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();
        
        if (user.Roles.Any(r => r.Id == (int) UserRoleEnum.Patient))
        {
            var referralsUnused = await _context.Referral
                .Include(r => r.Appointment)
                .Where(r => r.PatientId == user.Patient!.Id)
                .Select(r => new ReferralFetchResponse
                {
                    Id = r.Id,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    PatientId = r.PatientId,
                    GeneralPractitionerId = r.GeneralPractitionerId,
                    TreatmentId = r.TreatmentId,
                    SpecialismId = r.Treatment!.SpecialismId,
                    AppointmentId = r.Appointment != null ? r.Appointment.Id : null
                }).ToListAsync();
            return Ok(referralsUnused);
        }

        if (user.Roles.Any(r => r.Id == (int) UserRoleEnum.Gp))
        {
            var referralsGp = await _context.Referral
                .Include(r => r.Appointment)
                .Where(r => r.GeneralPractitionerId == user.Employee!.Id)
                .Select(r => new ReferralFetchResponse
                {
                    Id = r.Id,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    PatientId = r.PatientId,
                    GeneralPractitionerId = r.GeneralPractitionerId,
                    TreatmentId = r.TreatmentId,
                    SpecialismId = r.Treatment!.SpecialismId,
                    AppointmentId = r.Appointment != null ? r.Appointment.Id : null
                }).ToListAsync();
            return Ok(referralsGp);
        }

        return Forbid();
    }
    
    // GET /referral/active/own
    /// <summary>
    /// Fetches the current referrals for a patient/gp.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="ReferralFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("active/own")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetReferralActive()
    {
        var cutoffDate = DateTime.UtcNow.AddMonths(-2);
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();
        
        if (user.Roles.Any(r => r.Id == (int) UserRoleEnum.Patient))
        {
            var referralsUnused = await _context.Referral
                .Include(r => r.Appointment)
                .Where(r => r.PatientId == user.Patient!.Id)
                .Where(r => r.CreatedAt >= cutoffDate)
                .Select(r => new ReferralFetchResponse
                {
                    Id = r.Id,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    PatientId = r.PatientId,
                    GeneralPractitionerId = r.GeneralPractitionerId,
                    TreatmentId = r.TreatmentId,
                    SpecialismId = r.Treatment!.SpecialismId,
                    AppointmentId = r.Appointment != null ? r.Appointment.Id : null
                }).ToListAsync();
            return Ok(referralsUnused);
        }

        if (user.Roles.Any(r => r.Id == (int) UserRoleEnum.Gp))
        {
            var referralsGp = await _context.Referral
                .Include(r => r.Appointment)
                .Where(r => r.GeneralPractitionerId == user.Employee!.Id)
                .Where(r => r.CreatedAt >= cutoffDate)
                .Select(r => new ReferralFetchResponse
                {
                    Id = r.Id,
                    Description = r.Description,
                    CreatedAt = r.CreatedAt,
                    PatientId = r.PatientId,
                    GeneralPractitionerId = r.GeneralPractitionerId,
                    TreatmentId = r.TreatmentId,
                    SpecialismId = r.Treatment!.SpecialismId,
                    AppointmentId = r.Appointment != null ? r.Appointment.Id : null
                }).ToListAsync();
            return Ok(referralsGp);
        }

        return Forbid();
    }
}