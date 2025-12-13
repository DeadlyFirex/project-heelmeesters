using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.Response;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("employee")]
public class EmployeeController : ControllerBase
{
    private readonly SchemaDbContext _context;

    public EmployeeController(
        SchemaDbContext schemaDbContext)
    {
        _context = schemaDbContext;
    }

    // GET /employee/all
    /// <summary>
    /// Fetches all employees.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("all")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<EmployeeFetchResponse>>> GetEmployees()
    {
        return Ok(await _context.Employee
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName =  u.User!.LastName,
                Email = u.User!.Email,
                Gender =  u.User!.Gender,
                BigNumber =  u.BigNumber,
                Roles = u.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
            }).ToListAsync());
    }
    
    // GET /employee/{id}
    /// <summary>
    /// Fetches a single employee by Id.
    /// </summary>
    /// <param name="id">
    /// Id of Employee to Fetch, from route
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("{id}")]
    [Authorize]
    public async Task<ActionResult<EmployeeFetchResponse>> GetEmployeeById([FromRoute] int id)
    {
        var employee = await _context.Employee
            .Where(u => u.Id == id)
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName =  u.User!.LastName,
                Email = u.User!.Email,
                Gender =  u.User!.Gender,
                BigNumber = u.BigNumber,
                Roles = u.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
            }).FirstOrDefaultAsync();

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found." });
        }
        
        return Ok(employee);
    }
    
    [HttpGet]
    [Route("specialist/{specialismId}")]
    public async Task<ActionResult<IEnumerable<EmployeeFetchResponse>>> GetEmployeesBySpecialism([FromRoute] int specialismId)
    {
        var specialists = await _context.Employee
            .Where(e => e.Specializations.Any(s => s.Id == specialismId))
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = u.User!.Gender,
                BigNumber = u.BigNumber,
                Roles = u.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
            }).ToListAsync();

        if (specialists == null)
        {
            return NotFound(new { Message = $"No employees found with specialism ID {specialismId}." });
        }

        return Ok(specialists);
}
        // GET /users/general-practitioners
    [HttpGet("general-practitioners")]
    public async Task<IActionResult> GetGeneralPractitioners()
    {
        var gps = await _context.Employee
            .Include(e => e.Roles)
            .Where(e => e.Roles.Any(r => r.Code == "GPAA"))
            .Select(e => new 
            {
                id = e.Id,
                name = e.User.FirstName + " " + e.User.LastName
            })
            .ToListAsync();

        return Ok(gps);
    }

        // GET /users/insurers
    [HttpGet("insurers")]
    public async Task<IActionResult> GetInsurers()
    {
        var insurers = await _context.Insurer
            .Select(i => new
            {
                id = i.Id,
                name = i.Name
            })
            .ToListAsync();

        return Ok(insurers);
    }
}