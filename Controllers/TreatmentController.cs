using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("treatment")]
public class TreatmentController : ControllerBase
{
    private readonly SchemaDbContext _context;
    public TreatmentController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }
    
    // GET /treatment/{id}
    /// <summary>
    /// Fetches a single treatment by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Treatment to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="TreatmentFetchResponse"/>] </item>
    ///   <item> HTTP 404 if Treatment with Id not found </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<TreatmentFetchResponse>> GetTreatmentById([FromRoute] int id)
    {
        var treatment = await _context.Treatment
            .Where(t => t.Id == id)
            .Select(r => new TreatmentFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                SpecialismId = r.SpecialismId,
                Duration = r.Duration,
                Cost = r.Cost
            }).FirstOrDefaultAsync();
        if (treatment == null)
            return NotFound();
        return Ok(treatment);
    }

    // GET /treatment/all
    /// <summary>
    /// Fetches all treatments.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="TreatmentFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TreatmentFetchResponse>>> GetTreatments()
    {
        return Ok(await _context.Treatment
            .Select(r => new TreatmentFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                SpecialismId = r.SpecialismId,
                Duration = r.Duration,
                Cost = r.Cost
            }).ToListAsync());
    }

    // GET /treatment/by-specialism/{specialismId}
    /// <summary>
    /// Fetches a list of Treatments by specialismId.
    /// </summary>
    /// <param name="specialismId">
    /// Id of Specialism to Fetch Treatments for, from route
    /// </param>
    /// <returns>
    /// HTTP 200 with List[<see cref="TreatmentFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("by-specialism/{specialismId:int}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TreatmentFetchResponse>>> GetTreatmentsBySpecialismId([FromRoute] int specialismId)
    {
        return Ok(await _context.Treatment
            .Where(t => t.SpecialismId == specialismId)
            .Select(r => new TreatmentFetchResponse
            {
                Id = r.Id,
                Description = r.Description,
                SpecialismId = r.SpecialismId,
                Duration = r.Duration,
                Cost = r.Cost
            }).ToListAsync());
    }

    // POST /treatment/assign
    /// <summary>
    /// Assigns multiple treatments to an employee.
    /// </summary>
    /// <param name="employeeId">Id of the Employee</param>
    /// <param name="treatmentIds">List of Treatment IDs</param>
    /// <returns>
    /// HTTP 200 on success
    /// HTTP 400 on invalid input
    /// HTTP 404 if Employee or any Treatment not found
    /// </returns>
    [HttpPost]
    [Route("assign")]
    [Authorize]
    public async Task<ActionResult> AssignTreatmentsToEmployee([FromBody] List<int> treatmentIds)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return BadRequest(new { error = "Failed to retrieve employee ID." });
        }

        var employee = await _context.Employee.FirstOrDefaultAsync(e => e.UserId.ToString() == userIdClaim);
        if (employee == null)
        {
            return NotFound(new { error = "Employee not found." });
        }

        var treatments = await _context.Treatment.Where(t => treatmentIds.Contains(t.Id)).ToListAsync();
        if (treatments.Count != treatmentIds.Count)
        {
            return NotFound(new { error = "One or more treatments not found." });
        }

        // Assuming a many-to-many relationship
        foreach (var treatment in treatments)
        {
            if (!employee.Treatments.Contains(treatment))
            {
                employee.Treatments.Add(treatment);
            }
        }
        await _context.SaveChangesAsync();

        return Ok(new { message = "Treatments assigned successfully." });
    }

    // DELETE /treatment/{id}
    /// <summary>
    /// Deletes a treatment by Id.
    /// </summary>
    /// <param name="id">Id of Treatment to Delete</param>
    /// <returns>
    /// HTTP 204 on success
    /// HTTP 404 if Treatment not found
    /// </returns>
    [HttpDelete]
    [Route("{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteTreatment([FromRoute] int id)
    {
        var treatment = await _context.Treatment
            .Include(t => t.Employees)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (treatment == null)
        {
            return NotFound();
        }

        // Check for dependencies before deleting
        var isUsedInReferrals = await _context.Referral.AnyAsync(r => r.TreatmentId == id);
        if (isUsedInReferrals)
        {
            return BadRequest(new { Message = "Kan behandeling niet verwijderen, is in gebruik in een verwijzing." });
        }

        var isUsedInDeclarations = await _context.DeclarationLine.AnyAsync(dl => dl.TreatmentId == id);
        if (isUsedInDeclarations)
        {
            return BadRequest(new { Message = "Kan behandeling niet verwijderen, is in gebruik in een declaratie." });
        }

        // Clear associations with employees
        treatment.Employees.Clear();

        _context.Treatment.Remove(treatment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}