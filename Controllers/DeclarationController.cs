using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declaration")]
public class DeclarationController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public DeclarationController(SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // GET /declaration/{id}
    /// <summary>
    /// Fetches a single declaration with its related patient, appointment,
    /// specialist and insurer.
    /// </summary>
    /// <param name="id">
    /// Id of the declaration to fetch, from route.
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item>HTTP 200 with <see cref="DeclarationFetchResponse"/> when found.</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<DeclarationFetchResponse>> GetById([FromRoute] int id)
    {
        var declaration = await _context.Declaration
            .Include(d => d.Patient)!.ThenInclude(p => p.User)
            .Include(d => d.Appointment)
            .Include(d => d.Specialist)!.ThenInclude(e => e.User)
            .Include(d => d.Insurer)
            .Where(d => d.Id == id)
            .Select(d => new DeclarationFetchResponse
            {
                Id = d.Id,

                PatientId = d.PatientId,
                PatientFirstName = d.Patient!.User!.FirstName,
                PatientLastName = d.Patient!.User!.LastName,
                PatientEmail = d.Patient!.User!.Email,
                PatientGender = (int)d.Patient!.User!.Gender,
                PatientDateOfBirth = d.Patient!.DateOfBirth,

                AppointmentId = d.AppointmentId,
                AppointmentStartTime = d.Appointment!.StartTime,
                AppointmentEndTime = d.Appointment!.EndTime,
                AppointmentRemark = d.Appointment!.Remark,

                SpecialistId = d.SpecialistId,
                SpecialistName = d.Specialist!.User!.FirstName + " " +
                                 d.Specialist!.User!.LastName,

                InsurerId = d.InsurerId,
                InsurerName = d.Insurer!.Name,
                InsurerPhoneNumber = d.Insurer!.PhoneNumber,
                InsurerEmail = d.Insurer!.Email,

                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt,
            })
            .FirstOrDefaultAsync();

        if (declaration == null)
        {
            return NotFound(new { Message = $"Declaration with ID {id} not found." });
        }

        return Ok(declaration);
    }

    // GET /declaration/all
    /// <summary>
    /// Fetches all declarations with their related patient, appointment,
    /// specialist and insurer.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item>HTTP 200 with List[<see cref="DeclarationFetchResponse"/>].</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<DeclarationFetchResponse>>> GetAll()
    {
        var declarations = await _context.Declaration
            .Include(d => d.Patient)!.ThenInclude(p => p.User)
            .Include(d => d.Appointment)
            .Include(d => d.Specialist)!.ThenInclude(e => e.User)
            .Include(d => d.Insurer)
            .Select(d => new DeclarationFetchResponse
            {
                Id = d.Id,

                PatientId = d.PatientId,
                PatientFirstName = d.Patient!.User!.FirstName,
                PatientLastName = d.Patient!.User!.LastName,
                PatientEmail = d.Patient!.User!.Email,
                PatientGender = (int)d.Patient!.User!.Gender,
                PatientDateOfBirth = d.Patient!.DateOfBirth,

                AppointmentId = d.AppointmentId,
                AppointmentStartTime = d.Appointment!.StartTime,
                AppointmentEndTime = d.Appointment!.EndTime,
                AppointmentRemark = d.Appointment!.Remark,

                SpecialistId = d.SpecialistId,
                SpecialistName = d.Specialist!.User!.FirstName + " " +
                                 d.Specialist!.User!.LastName,

                InsurerId = d.InsurerId,
                InsurerName = d.Insurer!.Name,
                InsurerPhoneNumber = d.Insurer!.PhoneNumber,
                InsurerEmail = d.Insurer!.Email,

                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt,
            })
            .ToListAsync();

        return Ok(declarations);
    }
}