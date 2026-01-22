using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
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
            .Include(e => e.User!.Roles)
            .Include(e => e.Specializations)
            .Include(e => e.Treatments)
            .Where(u => u.Id == id)
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int) u.User!.Gender,
                BigNumber = u.BigNumber,
                UserId = u.UserId,
                    Roles = u.User.Roles.Select(r => r.Code).ToList(),
                    Specializations = u.Specializations.Select(s => s.Code).ToList(),
                    TreatmentIds = u.Treatments.Select(t => t.Id).ToList(),
                    Active = u.Active,
                }).FirstOrDefaultAsync();

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found." });
        }

        return Ok(employee);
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
            .Include(e => e.Treatments)
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int) u.User!.Gender,
                BigNumber = u.BigNumber,
                UserId = u.UserId,
                Roles = u.User.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
                TreatmentIds = u.Treatments.Select(t => t.Id).ToList(),
                Active = u.Active,
            }).ToListAsync());
    }

    // GET /employee/filter-by/specialism/{specialismId}
    [HttpGet]
    [Route("filter-by/specialism/{specialismId:int}")]
    public async Task<ActionResult<IEnumerable<EmployeeFetchResponse>>> GetEmployeesBySpecialism(
        [FromRoute] int specialismId)
    {
        var specialists = await _context.Employee
            .Include(e => e.Treatments)
            .Where(e => e.Specializations.Any(s => s.Id == specialismId) && e.User != null)
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int) u.User!.Gender,
                BigNumber = u.BigNumber,
                UserId = u.UserId,
                Roles = u.User.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
                TreatmentIds = u.Treatments.Select(t => t.Id).ToList(),
                Active = u.Active,
            }).ToListAsync();

        if (specialists.Count == 0)
        {
            return NotFound(new { Message = $"No employees found with specialism ID {specialismId}." });
        }

        return Ok(specialists);
    }

    // GET /employee/filter-by/gp/all
    [HttpGet]
    [Route("filter-by/gp/all")]
    [Authorize]
    public async Task<ActionResult<EmployeeFetchResponse>> GetEmployeesFilterByGp()
    {
        return Ok(await _context.Employee
            .Include(e => e.Treatments)
            .Where(e => e.User != null && e.User.Roles.Any(s => s.Id == (int) UserRoleEnum.Gp))
            .Select(u => new EmployeeFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
                Email = u.User!.Email,
                Gender = (int) u.User!.Gender,
                BigNumber = u.BigNumber,
                UserId = u.UserId,
                Roles = u.User.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
                TreatmentIds = u.Treatments.Select(t => t.Id).ToList(),
                Active = u.Active,
            }).ToListAsync());
    }
    
    // GET /employee/filter-by/gp/simple-all
    [HttpGet]
    [Route("filter-by/gp/simple-all")]
    public async Task<ActionResult<EmployeeSimpleFetchResponse>> GetEmployeesFilterByGpSimple()
    {
        return Ok(await _context.Employee
            .Where(e => e.User != null && e.User.Roles.Any(s => s.Id == (int) UserRoleEnum.Gp))
            .Select(u => new EmployeeSimpleFetchResponse
            {
                Id = u.Id,
                FirstName = u.User!.FirstName,
                LastName = u.User!.LastName,
            }).ToListAsync());
    }
    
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
        if (user == null) return Unauthorized();

        var employee = await _context.Employee
            .Include(e => e.User!.Roles)
            .Include(e => e.Specializations)
            .Include(e => e.Treatments)
            .FirstOrDefaultAsync(e => e.UserId == user.Id);

        if (employee?.User == null) return Unauthorized();

        return Ok(new EmployeeFetchResponse
        {
            Id = employee.Id,
            FirstName = employee.User.FirstName,
            LastName =  employee.User.LastName,
            Email = employee.User.Email,
            Gender = (int) employee.User.Gender,
            BigNumber =  employee.BigNumber,
            UserId = employee.UserId,
                Roles = employee.User.Roles.Select(r => r.Code).ToList(),
                Specializations = employee.Specializations.Select(s => s.Code).ToList(),
                TreatmentIds = employee.Treatments.Select(t => t.Id).ToList(),
                Active = employee.Active,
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
                Gender = (int)p.User!.Gender,
                DateOfBirth = p.DateOfBirth,
                UserId = p.UserId,
                InsurerId = p.InsurerId,
                GeneralPractitionerId = p.GeneralPractitionerId,
            }).ToListAsync();

        return Ok(patients);
    }

    // POST /employee/{id}/assign-treatments
    [HttpPost]
    [Route("{id:int}/assign-treatments")]
    [Authorize]
    public async Task<IActionResult> AssignTreatments([FromRoute] int id, [FromBody] AssignTreatmentsRequest request)
    {
        var employee = await _context.Employee
            .Include(e => e.Treatments) 
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found." });
        }

        // Clear existing treatments
        employee.Treatments.Clear();

        // If no new treatments are provided, we're done
        if (request.TreatmentIds == null || !request.TreatmentIds.Any())
        {
            await _context.SaveChangesAsync();
            return Ok(new { Message = "All treatments have been unassigned." });
        }

        var treatments = await _context.Treatment
            .Where(t => request.TreatmentIds.Contains(t.Id))
            .ToListAsync();

        if (treatments.Count != request.TreatmentIds.Distinct().Count())
        {
            return BadRequest(new { Message = "One or more treatments not found." });
        }

        // Add the new set of treatments
        foreach (var treatment in treatments)
        {
            employee.Treatments.Add(treatment);
        }
    
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Treatments successfully assigned." });
    }

    public class AssignTreatmentsRequest
    {
        public List<int> TreatmentIds { get; set; } = new();
    }
}