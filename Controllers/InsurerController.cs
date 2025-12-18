using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("insurer")]
public class InsurerController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public InsurerController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }
    
    // GET /insurer/{id}
    /// <summary>
    /// Fetches a single insurer by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Insurer to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="InsurerFetchResponse"/>] </item>
    ///   <item> HTTP 404 if Insurer with Id not found </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<InsurerFetchResponse>> GetInsurerById([FromRoute] int id)
    {
        var insurer = await _context.Insurer
            .Where(i => i.Id == id)
            .Select(i => new InsurerFetchResponse
            {
                Id = i.Id,
                Name = i.Name,
                Email = i.Email,
                PhoneNumber = i.PhoneNumber,
            }).FirstOrDefaultAsync();

        if (insurer == null)
        {
            return NotFound(new { Message = $"Insurer with ID {id} not found." });
        }
        
        return Ok(insurer);
    }

    // GET /insurer/all
    /// <summary>
    /// Fetches all insurers.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="EmployeeFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<InsurerFetchResponse>>> GetInsurers()
    {
        return Ok(await _context.Insurer
            .Select(i => new InsurerFetchResponse()
            {
                Id = i.Id,
                Name = i.Name,
                Email = i.Email,
                PhoneNumber = i.PhoneNumber,
            }).ToListAsync());
    }
    
    // GET /insurer/simple-all
    /// <summary>
    /// Fetches all basic insurer information.
    /// </summary>
    /// <returns>
    /// HTTP 200 with List[<see cref="InsurerSimpleFetchResponse"/>]
    /// </returns>
    [HttpGet]
    [Route("simple-all")]
    public async Task<ActionResult<IEnumerable<InsurerSimpleFetchResponse>>> GetInsurersSimple()
    {
        return Ok(await _context.Insurer
            .Select(i => new InsurerSimpleFetchResponse()
            {
                Id = i.Id,
                Name = i.Name,
            }).ToListAsync());
    }
    
    // GET /insurer/own
    /// <summary>
    /// Fetches the current user's insurer.
    /// </summary>
    /// <returns>
    /// HTTP 200 with <see cref="InsurerFetchResponse"/>
    /// </returns>
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<InsurerFetchResponse>> GetInsurerOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user == null) return Unauthorized();
        
        // Check if user is a patient
        if (user.Patient == null)
        {
            return Forbid();
        }

        return Ok(new InsurerFetchResponse
        {
            Id = user.Patient.Insurer.Id,
            Name = user.Patient.Insurer.Name,
            Email = user.Patient.Insurer.Email,
            PhoneNumber = user.Patient.Insurer.PhoneNumber,
        });
    }
}