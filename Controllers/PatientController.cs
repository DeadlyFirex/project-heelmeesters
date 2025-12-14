using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("patient")]
public class PatientController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public PatientController(
        SchemaDbContext context)
    {
        _context = context;
    }

    // GET /patient/all
    /// <summary>
    /// Fetches all patients.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<PatientFetchResponse>>> GetPatients()
    {
        return Ok(await _context.Patient
            .Select(u => new PatientFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int)u.User!.UserGenderEnum,
                DateOfBirth = u.DateOfBirth,
                UserId = u.UserId,
                InsurerId = u.InsurerId,
                GeneralPractitionerId = u.GeneralPractitionerId,
            }).ToListAsync());
    }
    
    // GET /patient/{id}
    /// <summary>
    /// Fetches a single patient by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Patient to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<PatientFetchResponse>> GetPatientById([FromRoute] int id)
    {
        var patient = await _context.Patient
            .Where(u => u.Id == id)
            .Select(u => new PatientFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int) u.User!.UserGenderEnum,
                DateOfBirth = u.DateOfBirth,
                UserId = u.UserId,
                InsurerId = u.InsurerId,
                GeneralPractitionerId = u.GeneralPractitionerId,
            }).FirstOrDefaultAsync();

        if (patient == null)
        {
            return NotFound(new { Message = $"Patient with ID {id} not found." });
        }

        return Ok(patient);
    }

    // GET /patient/{id}/referral/available
    /// <summary>
    /// Fetches the available referrals for a patient.
    /// </summary>
    /// <param name="id">
    /// Id of Patient to Fetch, from route
    /// </param>
    [HttpGet]
    [Route("{id}/referral/available")]
    public async Task<ActionResult<IEnumerable<ReferralFetchResponse>>> GetPatientReferrals([FromRoute] int id)
    {
        var cutoffDate = DateTime.UtcNow.AddMonths(-2);

        var referralsUnused = await _context.Referral
            .Where(r => r.PatientId == id)
            .Where(r => r.CreatedAt >= cutoffDate)
            //.Where(r => r.Appointment == null)
            .Select(r => new ReferralFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                PatientId = r.PatientId,
                GeneralPractitionerId = r.GeneralPractitionerId,
                TreatmentId = r.TreatmentId,
                SpecialismId = r.Treatment!.SpecialismId
            }).ToListAsync();
        return Ok(referralsUnused);
    }
    
    // GET /patient/own
    /// <summary>
    /// Fetches the current user's patient record.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<PatientFetchResponse>> GetPatientOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user?.Patient == null) return Unauthorized();
        var patient = user.Patient;

        return Ok(new PatientFetchResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Gender = (int) user.UserGenderEnum,
            DateOfBirth = patient.DateOfBirth,
            UserId = patient.UserId,
            InsurerId = patient.InsurerId,
            GeneralPractitionerId = patient.GeneralPractitionerId,
        });
    }
}