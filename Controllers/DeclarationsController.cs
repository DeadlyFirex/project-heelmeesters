using Microsoft.AspNetCore.Authorization;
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
            .Include(d => d.Lines)
            .Select(d => new DeclarationDto
            {
                Id = d.Id,
                PatientId = d.PatientId,
                AppointmentId = d.AppointmentId,
                SpecialistId = d.SpecialistId,
                InsurerId = d.InsurerId,
                CreatedAt = d.CreatedAt,
                SubmittedAt = d.SubmittedAt
            })
            .ToListAsync();

        return Ok(declarations);
    }
}