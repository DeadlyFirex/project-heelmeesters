using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("api/employee")] // Matcht met je frontend fetch url
public class EmployeeController : ControllerBase
{
    private readonly EmployeesDbContext _employeesDbContext;

    public EmployeeController(EmployeesDbContext employeesDbContext)
    {
        _employeesDbContext = employeesDbContext;
    }

    // GET /api/employee
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetEmployees()
    {
        var employees = await _employeesDbContext.Employee
            .Select(e => new
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                // Als je rollen of specialisaties wilt tonen:
                Roles = e.Roles.Select(r => r.Code).ToList(),
                Specializations = e.Specializations.Select(s => s.Code).ToList()
            })
            .ToListAsync();

        return Ok(employees);
    }
}