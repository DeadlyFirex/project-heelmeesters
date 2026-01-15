using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Form;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("declaration")]
[Authorize]
public class DeclarationController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public DeclarationController(SchemaDbContext context)
    {
        _context = context;
    }

    // POST /declaration
    [HttpPost]
    public async Task<ActionResult> CreateDeclaration([FromBody] DeclarationCreateForm form)
    {
        // Validate patient exists
        var patient = await _context.Patient.FirstOrDefaultAsync(p => p.Id == form.PatientId);
        if (patient == null)
        {
            return BadRequest(new { error = "Patiënt niet gevonden." });
        }

        // Validate appointment exists
        var appointment = await _context.Appointment.FirstOrDefaultAsync(a => a.Id == form.AppointmentId);
        if (appointment == null)
        {
            return BadRequest(new { error = "Afspraak niet gevonden." });
        }

        // Validate specialist exists
        var specialist = await _context.Employee.FirstOrDefaultAsync(e => e.Id == form.SpecialistId);
        if (specialist == null)
        {
            return BadRequest(new { error = "Specialist niet gevonden." });
        }

        // Validate insurer exists
        var insurer = await _context.Insurer.FirstOrDefaultAsync(i => i.Id == form.InsurerId);
        if (insurer == null)
        {
            return BadRequest(new { error = "Verzekeraar niet gevonden." });
        }

        // Create declaration
        var declaration = new Declaration
        {
            PatientId = form.PatientId,
            AppointmentId = form.AppointmentId,
            SpecialistId = form.SpecialistId,
            InsurerId = form.InsurerId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Declaration.Add(declaration);
        await _context.SaveChangesAsync();

        // Create declaration lines
        if (form.Lines != null && form.Lines.Any())
        {
            foreach (var line in form.Lines)
            {
                var declarationLine = new DeclarationLine
                {
                    DeclarationId = declaration.Id,
                    TreatmentId = line.TreatmentId,
                    Description = line.Description
                };
                _context.DeclarationLine.Add(declarationLine);
            }
            await _context.SaveChangesAsync();
        }

        return Ok(new { 
            message = "Declaratie succesvol aangemaakt.",
            declarationId = declaration.Id 
        });
    }
}

