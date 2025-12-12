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

    [HttpGet]
    [Route("all")]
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

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TreatmentFetchResponse>> GetTreatmentById([FromRoute] int id)
    {
        var treatment =  await _context.Treatment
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
}
