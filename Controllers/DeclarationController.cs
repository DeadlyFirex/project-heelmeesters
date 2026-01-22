using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declaration")]
public class DeclarationController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IDeclarationService _declarationService;
    private readonly IAuditService _auditService;

    public DeclarationController(SchemaDbContext schemaDbContext, IDeclarationService insurerService, IAuditService auditService)
    {
        _context = schemaDbContext;
        _declarationService = insurerService;
        _auditService = auditService;
    }
    
    // GET /declaration/{id}
    /// <summary>
    /// Fetches a specific declaration by its ID.
    /// </summary>
    /// <param name="id">Id of the declaration to fetch, from route</param>
    /// <returns>
    ///   <list type="bullet">
    ///     <item>HTTP 200 with <see cref="DeclarationFetchResponse"/></item>
    ///     <item>HTTP 404 if the declaration does not exist</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<DeclarationFetchResponse>> GetDeclarationById([FromRoute] int id)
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
                Lines = _context.DeclarationLine
                .Where(dl => dl.DeclarationId == d.Id)
                .Join(
                    _context.Treatment,
                    dl => dl.TreatmentId,
                    t => t.Id,
                    (dl, t) => new DeclarationLineFetchResponse
                    {
                        Id = dl.Id,
                        TreatmentId = t.Id,
                        Description = t.Description,
                        TreatmentDuration = t.Duration,
                        TreatmentCost = t.Cost
                    }
                ).ToList()
            })
            .FirstOrDefaultAsync();

        if (declaration == null)
            return NotFound($"Declaration with ID {id} not found.");

        return Ok(declaration);
    }
    
    // GET /declaration/all
    /// <summary>
    /// Fetches all declarations
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///     <item>HTTP 200 with List[<see cref="DeclarationFetchResponse"/>]</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<DeclarationFetchResponse>>> GetDeclarations()
    {
        var declarations = await _context.Declaration
            .Select(d => new DeclarationFetchResponse
            {
                Id = d.Id,
                PatientId = d.PatientId,
                AppointmentId = d.AppointmentId,
                SpecialistId = d.SpecialistId,
                InsurerId = d.InsurerId,
                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt,
                Lines = _context.DeclarationLine
                .Where(dl => dl.DeclarationId == d.Id)
                .Join(
                    _context.Treatment,
                    dl => dl.TreatmentId,
                    t => t.Id,
                    (dl, t) => new DeclarationLineFetchResponse
                    {
                        Id = dl.Id,
                        TreatmentId = t.Id,
                        Description = t.Description,
                        TreatmentDuration = t.Duration,
                        TreatmentCost = t.Cost
                    }
                ).ToList()
            })
            .ToListAsync();

        return Ok(declarations);
    }

    // GET /declaration/{declarationId}/lines
    /// <summary>
    /// Fetches all declaration lines for a declaration.
    /// </summary>
    /// <param name="declarationId">
    /// Id of the declaration to fetch lines for, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///     <item>HTTP 200 with List[<see cref="DeclarationLineFetchResponse"/>]</item>
    ///     <item>HTTP 404 if the declaration does not exist</item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{declarationId:int}/lines")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<DeclarationLineFetchResponse>>> GetDeclarationLinesById(
        int declarationId)
    {
        var lines = await _context.DeclarationLine
            .Where(dl => dl.DeclarationId == declarationId)
            .Join(
                _context.Treatment,
                dl => dl.TreatmentId,
                t => t.Id,
                (dl, t) => new DeclarationLineFetchResponse
                {
                    Id = dl.Id,
                    TreatmentId = t.Id,
                    Description = t.Description,
                    TreatmentDuration = t.Duration,
                    TreatmentCost = t.Cost
                }
            )
            .ToListAsync();

        return Ok(lines);
    }
    
    // POST /declaration/{id}/submit
    /// <summary>
    /// Submits a declaration to the insurer.
    /// </summary>
    /// <param name="id">
    /// Id of the declaration to submit, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///     <item>HTTP 200 with <see cref="DeclarationSubmissionResponse"/></item>
    ///     <item>HTTP 400 if the declaration is already submitted or invalid</item>
    ///     <item>HTTP 404 if the declaration does not exist</item>
    ///   </list>
    /// </returns>
    [HttpPost]
    [Route("{id:int}/submit")]
    [Authorize]
    public async Task<ActionResult<DeclarationSubmissionResponse>> PostDeclarationById([FromRoute] int id)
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

        var submittedLines = new List<DeclarationLineSubmissionResponse>();

        foreach (var line in declaration.Lines)
        {
            var dto = new DeclarationSubmissionForm
            {
                PolicyNumber = $"{declaration.Insurer!.Name.ToUpper().Replace(" ", "-")}-{line.Treatment!.Code}",
                TreatmentCode = line.Treatment.Code,
                Cost = line.Treatment.Cost
            };

            await _declarationService.SubmitAsync(dto);

            submittedLines.Add(new DeclarationLineSubmissionResponse 
            {
                PolicyNumber = dto.PolicyNumber,
                TreatmentCode = dto.TreatmentCode,
                Cost = dto.Cost
            });
        }

        declaration.SubmittedAt = DateTime.UtcNow.AddHours(1);

        await _auditService.LogAsync(AuditTypeEnum.DeclarationSubmitted, $"Declaration {id} submitted");
        await _context.SaveChangesAsync();

        return Ok(new DeclarationSubmissionResponse
        {
            Id = id,
            Status = "Submitted",
            Lines = submittedLines
        });
    }
}