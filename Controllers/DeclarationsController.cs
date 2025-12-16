using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declarations")]
public class DeclarationsController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public DeclarationsController(SchemaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeclarationDto>>> GetDeclarations()
    {
        var declarations = await _context.Declaration
    .Select(d => new DeclarationDto
    {
        Id = d.Id,
        PatientId = d.PatientId,
        PatientFirstName = d.Patient.User!.FirstName,
        PatientLastName = d.Patient.User!.LastName,
        PatientEmail = d.Patient.User!.Email,
        SpecialistId = d.SpecialistId,
        SpecialistFirstName = d.Specialist.User!.FirstName,
        SpecialistLastName = d.Specialist.User!.LastName,
        InsurerId = d.InsurerId,
        Insurer = d.Insurer != null ? d.Insurer.Name : "Onbekende verzekeraar",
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
}