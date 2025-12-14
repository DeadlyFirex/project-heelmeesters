using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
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

    // GET /insurer/all
    /// <summary>
    /// Fetches all insurers.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<InsurerFetchResponse>>> GetEmployees()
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
    
    // GET /insurer/{id}
    /// <summary>
    /// Fetches a single insurer by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Employee to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="InsurerFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<InsurerFetchResponse>> GetEmployeeById([FromRoute] int id)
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
}