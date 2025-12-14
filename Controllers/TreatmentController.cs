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

    // GET /treatment/all
    /// <summary>
    /// Fetches all treatments.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="TreatmentFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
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

    // GET /treatment/specialism/{specialismId}
    /// <summary>
    /// Fetches a list of Treatments by specialismId.
    /// </summary>
    /// <param name="specialismId">
    /// Id of Specialism to Fetch Treatments for, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="TreatmentFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("specialism/{specialismId:int}")]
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
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<TreatmentFetchResponse>> GetTreatmentById([FromRoute] int id)
    {
        var treatment =  await _context.Treatment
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
}