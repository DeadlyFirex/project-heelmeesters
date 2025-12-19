using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Downstream.Models.DTO;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declaration")]
public class DeclarationController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IInsurerDeclarationService _insurerService;

    public DeclarationController(SchemaDbContext schemaDbContext, IInsurerDeclarationService insurerService)
    {
        _context = schemaDbContext;
        _insurerService = insurerService;
    }

    // GET /declaration/{id}
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<DeclarationFetchResponse>> GetById(int id)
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

                Lines = new List<DeclarationLineResponse>()
            })
            .FirstOrDefaultAsync();

        if (declaration == null)
            return NotFound($"Declaration with ID {id} not found.");

        return Ok(declaration);
    }

    // GET /declaration/all
    [HttpGet("all")]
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

                Lines = new List<DeclarationLineResponse>()
            })
            .ToListAsync();

        return Ok(declarations);
    }

    // GET /declaration/{id}/lines
    [HttpGet("{declarationId:int}/lines")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<DeclarationLineResponse>>> GetDeclarationLines(
        int declarationId)
    {
        var lines = await _context.DeclarationLine
            .Where(dl => dl.DeclarationId == declarationId)
            .Join(
                _context.Treatment,
                dl => dl.TreatmentId,
                t => t.Id,
                (dl, t) => new DeclarationLineResponse
                {
                    Id = dl.Id,
                    TreatmentId = t.Id,
                    TreatmentDescription = t.Description,
                    TreatmentDuration = t.Duration,
                    TreatmentCost = t.Cost
                }
            )
            .ToListAsync();

        return Ok(lines);
    }

    // POST /declaration/{id}/submit
    [HttpPost("{id:int}/submit")]
    //[Authorize]
    public async Task<IActionResult> SubmitDeclaration(int id)
    {
        var declaration = await _context.Declaration
            .Include(d => d.Lines)
                .ThenInclude(l => l.Treatment)
            .Include(d => d.Insurer)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (declaration == null)
            return NotFound($"Declaration {id} not found.");

        if (declaration.SubmittedAt != null)
            return BadRequest("Declaration already submitted.");

        var submittedLines = new List<DeclarationSubmitLineResponse>();

        foreach (var line in declaration.Lines)
        {
            var dto = new InsurerDeclarationRequestDto
            {
                PolicyNumber = $"{declaration.InsurerId}-{line.Treatment.Code}",
                TreatmentCode = line.Treatment.Code,
                Cost = line.Treatment.Cost
            };

            // downstream call
            await _insurerService.SubmitAsync(dto);

            submittedLines.Add(new DeclarationSubmitLineResponse
            {
                PolicyNumber = dto.PolicyNumber,
                TreatmentCode = dto.TreatmentCode,
                Cost = dto.Cost
            });
        }

        declaration.SubmittedAt = DateTime.UtcNow;

        _context.Audit.Add(new Audit
        {
            CreatedAt = DateTime.UtcNow,
            TypeEnum = AuditTypeEnum.DeclarationSubmitted,
            Details = $"Declaration {id} submitted"
        });

        await _context.SaveChangesAsync();

        return Ok(new DeclarationSubmitResponse
        {
            DeclarationId = id,
            Status = "Submitted",
            Lines = submittedLines
        });
    }
}