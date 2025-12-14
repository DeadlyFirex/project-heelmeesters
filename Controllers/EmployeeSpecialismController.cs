using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("specialism")]
public class EmployeeSpecialismController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public EmployeeSpecialismController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // GET /specialism/{id}
    /// <summary>
    /// Fetches a single specialism by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Specialism to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeSpecialismFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id:int}")]
    [Authorize]
    public async Task<ActionResult<EmployeeSpecialismFetchResponse>> GetSpecialismById([FromRoute] int id)
    {
        var employee = await _context.EmployeeSpecialism
            .Where(u => u.Id == id)
            .Select(u => new EmployeeSpecialismFetchResponse
            {
                Id = u.Id,
                Name = u.Name,
                Description = u.Description,
                Code = u.Code
            }).FirstOrDefaultAsync();

        if (employee == null)
        {
            return NotFound(new { Message = $"Specialism with ID {id} not found." });
        }

        return Ok(employee);
    }

    // GET /specialism/own
    /// <summary>
    /// Fetches the current users specialisms.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeSpecialismFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<EmployeeSpecialismFetchResponse>> GetEmployeeOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user?.Employee == null) return Unauthorized();
        var employeeSpecializations = user.Employee.Specializations;
        
        return Ok(employeeSpecializations);
    }

    // GET /specialism/all
    /// <summary>
    /// Fetches all available employee specialisms (Id and Name) for dropdowns.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with anonymous list of specialism objects </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<EmployeeSpecialismFetchResponse>> GetSpecialisms()
    {
        return Ok(await _context.EmployeeSpecialism
            .Select(s => new EmployeeSpecialismFetchResponse
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Code = s.Code
            }).ToListAsync());
    }
}