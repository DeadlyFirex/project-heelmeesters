using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declarations")]
public class DeclarationsController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IAuditService _auditService;

    public DeclarationsController(SchemaDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeclarationDto>>> GetDeclarations()
    {
        var declarations = await _context.Declaration
    .Select(d => new DeclarationDto
    {
        Id = d.Id,
        PatientId = d.PatientId,
        AppointmentId = d.AppointmentId,
        SpecialistId = d.SpecialistId,
        InsurerId = d.InsurerId,
        Insurer = d.Insurer != null ? d.Insurer.Name : "Onbekende verzekeraar",
        Status = string.IsNullOrWhiteSpace(d.Status) ? DeclarationStatus.NotSubmitted: d.Status,
        CreatedAt = d.CreatedAt,
        SubmittedAt = d.SubmittedAt,
        Lines = d.Lines
            .Select(l => new DeclarationLineDto
            {
                Id = l.Id,
                TreatmentId = l.TreatmentId,
                DeclarationId = l.DeclarationId,
                Description = l.Description
            })
            .ToList()
    })
    .ToListAsync();

        return Ok(declarations);
    }

    [HttpPost("{id:int}/submit")]
    public async Task<ActionResult<DeclarationDto>> SubmitDeclaration(int id)
    {
        var declaration = await _context.Declaration
            .Include(d => d.Insurer)
            .Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (declaration == null)
            return NotFound();

        declaration.Status = DeclarationStatus.Submitted;
        declaration.SubmittedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditType.DeclarationSubmit,
            $"Declaration {declaration.Id} has been submitted to insurer {declaration.InsurerId}."
        );

        var dto = new DeclarationDto
        {
            Id = declaration.Id,
            PatientId = declaration.PatientId,
            AppointmentId = declaration.AppointmentId,
            SpecialistId = declaration.SpecialistId,
            InsurerId = declaration.InsurerId,
            Insurer = declaration.Insurer != null ? declaration.Insurer.Name : "Onbekende verzekeraar",
            Status = declaration.Status,
            CreatedAt = declaration.CreatedAt,
            SubmittedAt = declaration.SubmittedAt,
            Lines = declaration.Lines
                .Select(l => new DeclarationLineDto
                {
                    Id = l.Id,
                    TreatmentId = l.TreatmentId,
                    DeclarationId = l.DeclarationId,
                    Description = l.Description
                })
                .ToList()
        };

        return Ok(dto);
    }
}