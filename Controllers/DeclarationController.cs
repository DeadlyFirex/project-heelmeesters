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
    private readonly IDeclarationService _DeclarationService;

    public DeclarationController(SchemaDbContext schemaDbContext, IDeclarationService insurerService)
    {
        _context = schemaDbContext;
        _DeclarationService = insurerService;
    }

    /// <summary>
    /// Retrieves a specific declaration by its unique identifier.
    /// </summary>
    /// <param name="id">The ID of the declaration to retrieve.</param>
    /// <returns>A declaration object if found.</returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<DeclarationFetchResponse>> GeGetDeclarationByIdtById([FromRoute] int id)
    {
        var declaration = await _context.Declaration
            .Where(d => d.Id == id)
            .Select(d => new DeclarationFetchResponse
            {
                Id = d.Id,
                PatientId = d.PatientId,
                AppointmentId = d.AppointmentId,
                SpecialistId = d.SpecialistId,
                InsurerId = d.InsurerId,
                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt,

                Lines = new List<DeclarationLineResponse>()
            })
            .FirstOrDefaultAsync();

        if (declaration == null)
            return NotFound($"Declaration with ID {id} not found.");

        return Ok(declaration);
    }

    /// <summary>
    /// Retrieves a list of all available declarations.
    /// </summary>
    /// <returns>A collection of all declaration records.</returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<DeclarationFetchResponse>>> GetDeclarations()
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
                AppointmentId = d.AppointmentId,
                SpecialistId = d.SpecialistId,
                InsurerId = d.InsurerId,

                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt,

                Lines = new List<DeclarationLineResponse>()
            })
            .ToListAsync();

        return Ok(declarations);
    }

    /// <summary>
    /// Retrieves all individual lines (treatments) associated with a specific declaration.
    /// </summary>
    /// <param name="declarationId">The ID of the declaration for which lines are requested.</param>
    /// <returns>A list of declaration lines with treatment details.</returns>
    [HttpGet]
    [Route("{declarationId:int}/lines")]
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

    /// <summary>
    /// Submits a pending declaration to the external insurer service and updates its status.
    /// </summary>
    /// <remarks>
    /// This process iterates through all lines in the declaration, performs a downstream call 
    /// for each treatment, and creates an audit log upon completion.
    /// </remarks>
    /// <param name="id">The ID of the declaration to be submitted.</param>
    /// <returns>A summary of the submission status and processed lines.</returns>
    [HttpPost]
    [Route("{id:int}/submit")]
    //[Authorize]
    public async Task<IActionResult> SubmitDeclaration([FromRoute] int id)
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
            if (line.Treatment == null)
                return BadRequest($"Treatment for DeclarationLine {line.Id} is missing.");

            var dto = new DeclarationSubmissionForm
            {
                PolicyNumber = $"{declaration.InsurerId}-{line.Treatment.Code}",
                TreatmentCode = line.Treatment.Code,
                Cost = line.Treatment.Cost
            };

            // downstream call
            await _DeclarationService.SubmitAsync(dto);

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