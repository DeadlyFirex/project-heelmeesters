using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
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
                Gender = (int) u.User!.UserGenderEnum,
                BigNumber =  u.BigNumber,
                UserId = u.UserId,
                Roles = u.User.Roles.Select(r => r.Code).ToList(),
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
    [Route("{id:int}")]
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
                Gender = (int) u.User!.UserGenderEnum,
                BigNumber =  u.BigNumber,
                UserId = u.UserId,
                Roles = u.User.Roles.Select(r => r.Code).ToList(),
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
    // GET /employee/own
    /// <summary>
    /// Fetches the current user's employee record.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="EmployeeFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("own")]
    [Authorize]
    public async Task<ActionResult<EmployeeFetchResponse>> GetEmployeeOwn()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user?.Employee == null) return Unauthorized();
        var employee = user.Employee;

        return Ok(new EmployeeFetchResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName =  user.LastName,
            Email = user.Email,
            Gender = (int) user.UserGenderEnum,
            BigNumber =  employee.BigNumber,
            UserId = employee.UserId,
            Roles = user.Roles.Select(r => r.Code).ToList(),
            Specializations = employee.Specializations.Select(s => s.Code).ToList(),
        });
    }

    // GET /employee/own/patients
    /// <summary>
    /// Fetches the current user's patients.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with List[<see cref="PatientFetchResponse"/>] </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("own/patients")]
    [Authorize]
    public async Task<ActionResult<EmployeeFetchResponse>> GetEmployeeOwnPatients()
    {
        var user = await this.GetCurrentUserAsync(_context);
        if (user?.Employee == null) return Unauthorized();
        var employee = user.Employee;

        var patients = await _context.Patient
            .Where(p => p.GeneralPractitionerId == employee.Id)
            .Select(p => new PatientFetchResponse
            {
                Id = p.Id,
                FirstName = p.User!.FirstName,
                LastName = p.User!.LastName,
                Email = p.User!.Email,
                Gender = (int)p.User!.UserGenderEnum,
                DateOfBirth = p.DateOfBirth,
                UserId = p.UserId,
                InsurerId = p.InsurerId,
                GeneralPractitionerId = p.GeneralPractitionerId,
            }).ToListAsync();

        return Ok(patients);
    }

    // GET /employee/specialisms
    /// <summary>
    /// Fetches all available employee specialisms (Id and Name) for dropdowns.
    /// </summary>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 200 with anonymous list of specialism objects </item>
    ///   </list>
    /// </returns>
    [HttpGet]
    [Route("specialisms")]
    public async Task<IActionResult> GetSpecialisms()
    {
        var specialisms = await _context.EmployeeSpecialism
            .Select(s => new
            {
                id = s.Id,
                name = s.Name
            })
            .ToListAsync();

        return Ok(specialisms);
    }
}