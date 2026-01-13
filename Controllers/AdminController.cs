using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Services;
using System.Text.Json;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Database.Models;
namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("admin")]
public class AdminController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IUserImportService _userImportService;
    private readonly IEmployeeImportService _employeeImportService;
    private readonly IAuditService _auditService;

    public AdminController(
        SchemaDbContext schemaDbContext,
        IUserImportService userImportService,
        IEmployeeImportService employeeImportService,
        IAuditService auditService)
    {
        _context = schemaDbContext;
        _userImportService = userImportService;
        _employeeImportService = employeeImportService;
        _auditService = auditService;
    }

    // PATCH /admin/user/{userId}/role/{roleId}
    /// <summary>
    /// Assigns a role to a user.
    /// </summary>
    /// <param name="userId">
    /// Id of User to update, from route
    /// </param>
    /// <param name="roleId">
    /// Id of Role to assign, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="UserRolePatchResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if User with Id not found </item>
    /// <item> HTTP 404 if Role with Id not found </item>
    /// </list>
    /// </returns>
    // PATCH /admin/user/{userId}/role/{roleId}
    [HttpPatch]
    [Route("user/{userId:int}/role/{roleId:int}")]
    [Authorize]
    public async Task<ActionResult<UserRolePatchResponse>> PatchUserAssignRoleId([FromRoute] int userId, [FromRoute] int roleId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
            return Forbid();

        var user = await _context.User
            .Include(u => u.Roles)
            .Include(u => u.Employee!)
                .ThenInclude(e => e.Specializations)
            .Include(u => u.Patient)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return NotFound(new { Message = $"User with ID {userId} not found." });

        var role = await _context.UserRole.FirstOrDefaultAsync(r => r.Id == roleId);
        if (role == null)
            return NotFound(new { Message = $"Role with ID {roleId} not found." });

        if (!user.Roles.Any(r => r.Id == role.Id))
            user.Roles.Add(role);

        // --- Employee aanmaken indien nodig ---
        var rolesRequiringEmployee = new[] { (int)UserRoleEnum.Gp, (int)UserRoleEnum.Specialist, (int)UserRoleEnum.Administration };
        if (rolesRequiringEmployee.Contains(role.Id) && user.Employee == null)
        {
            var newEmployee = new Employee
            {
                UserId = user.Id,
                BigNumber = "11111111110",
                Active = true
            };
            _context.Employee.Add(newEmployee);
            await _context.SaveChangesAsync();
            user.Employee = newEmployee;
        }

        // --- Patient aanmaken indien nodig ---
        var rolesRequiringPatient = new[] { (int)UserRoleEnum.Patient };
        if (rolesRequiringPatient.Contains(role.Id) && user.Patient == null)
        {
            var dob = DateTime.Today.AddYears(-new Random().Next(18, 66));
            var insurer = await _context.Insurer.FirstOrDefaultAsync() 
                        ?? throw new InvalidOperationException("No Insurer exists in DB.");
            var generalPractitioner = user.Employee ?? await _context.Employee.FirstOrDefaultAsync();
            var generalPractitionerId = generalPractitioner?.Id ?? 0;

            var newPatient = new Patient
            {
                UserId = user.Id,
                DateOfBirth = dob,
                InsurerId = insurer.Id,
                GeneralPractitionerId = generalPractitionerId
            };
            _context.Patient.Add(newPatient);
            await _context.SaveChangesAsync();
            user.Patient = newPatient;
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.RoleAssign,
            $"Admin {currentUser.Email} assigned role {role.Code} to user {user.Email} (UserId={user.Id})."
        );

        return Ok(new UserRolePatchResponse 
        {
            Id = user.Id,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Code).ToList()
        });
    }
    // DELETE /admin/user/{userId}/role/{roleId}
    /// <summary>
    /// Removes a role from a user.
    /// </summary>
    /// <param name="userId">
    /// Id of User to update, from route
    /// </param>
    /// <param name="roleId">
    /// Id of Role to remove, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="UserRolePatchResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if User with Id not found </item>
    /// <item> HTTP 404 if Role with Id not found </item>
    /// </list>
    /// </returns>
    [HttpDelete]
    [Route("user/{userId:int}/role/{roleId:int}")]
    [Authorize]
    public async Task<ActionResult<UserRolePatchResponse>> PatchUserRemoveRoleId([FromRoute] int userId, [FromRoute] int roleId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        var user = await _context.User
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {userId} not found." });
        }
        var role = await _context.UserRole.FirstOrDefaultAsync(r => r.Id == roleId);
        if (role == null)
        {
            return NotFound(new { Message = $"Role with ID {roleId} not found." });
        }
        
        // 🚫 Admin-rol mag nooit verwijderd worden
        if (role.Id == (int)UserRoleEnum.Admin)
        {
            return BadRequest(new
            {
                Message = "The Admin role cannot be removed from a user."
            });
        }

        user.Roles.Remove(role);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.RoleRemove,
            $"Admin {currentUser.Email} removed role {role.Code} from user {user.Email} (UserId={user.Id})."
        );

        return Ok(new UserRolePatchResponse
        {
            Id = user.Id,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Code).ToList()
        });
    }

        // PATCH /admin/employee/{employeeId}/specialism/{specialismId}
    /// <summary>
    /// Assigns an EmployeeSpecialism to an employee.
    /// </summary>
    /// <param name="employeeId">
    /// Id of Employee to update, from route
    /// </param>
    /// <param name="specialismId">
    /// Id of EmployeeSpecialism to assign, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="EmployeeSpecialismPatchResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if Employee with Id not found </item>
    /// <item> HTTP 404 if EmployeeSpecialism with Id not found </item>
    /// </list>
    /// </returns>
    [HttpPatch]
    [Route("employee/{employeeId:int}/specialism/{specialismId:int}")]
    [Authorize]
    public async Task<ActionResult<EmployeeSpecialismPatchResponse>> PatchEmployeeAssignSpecialismId
        ([FromRoute] int employeeId, [FromRoute] int specialismId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }

        var employee = await _context.Employee
            .Include(e => e.Specializations)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (employee == null)
        {
            return NotFound();
        }

        var specialism = await _context.EmployeeSpecialism.FirstOrDefaultAsync(s => s.Id == specialismId);
        if (specialism == null)
        {
            return NotFound();
        }
        employee.Specializations.Add(specialism);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.EmployeeSpecialismAssign,
            $"Admin {currentUser.Email} assigned specialism {specialism.Code} to employee {employee.Id}."
        );

        return Ok(new EmployeeSpecialismPatchResponse
        {
            Id = employee.Id,
            Specializations = employee.Specializations.Select(s => s.Code).ToList()
        });
    }

        // DELETE /admin/employee/{employeeId}/specialism/{specialismId}
    /// <summary>
    /// Removes an EmployeeSpecialism from an employee.
    /// </summary>
    /// <param name="employeeId">
    /// Id of Employee to update, from route
    /// </param>
    /// <param name="specialismId">
    /// Id of EmployeeSpecialism to remove, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="EmployeeSpecialismPatchResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if Employee with Id not found </item>
    /// <item> HTTP 404 if EmployeeSpecialism with Id not found </item>
    /// </list>
    /// </returns>
    [HttpDelete]
    [Route("employee/{employeeId:int}/specialism/{specialismId:int}")]
    [Authorize]
    public async Task<ActionResult<EmployeeSpecialismPatchResponse>> PatchEmployeeRemoveSpecialismId
        ([FromRoute] int employeeId, [FromRoute] int specialismId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
        {
            return Forbid();
        }

        var employee = await _context.Employee
            .Include(e => e.Specializations)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (employee == null)
        {
            return NotFound();
        }
            

        var specialism = await _context.EmployeeSpecialism.FirstOrDefaultAsync(s => s.Id == specialismId);
        if (specialism == null)
        {
            return NotFound();
        }

        employee.Specializations.Remove(specialism);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.EmployeeSpecialismRemove,
            $"Admin {currentUser.Email} removed specialism {specialism.Code} from employee {employee.Id}."
        );

        return Ok(new EmployeeSpecialismPatchResponse
        {
            Id = employee.Id,
            Specializations = employee.Specializations.Select(s => s.Code).ToList()
        });
    }

    // PATCH /admin/employee/{employeeId}/active
    /// <summary>
    /// Sets an employee as active.
    /// </summary>
    /// <param name="employeeId">
    /// Id of Employee to update, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="EmployeePatchActivityResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if Employee with Id not found </item>
    /// </list>
    /// </returns>
    [HttpPatch]
    [Route("employee/{employeeId:int}/active")]
    [Authorize]
    public async Task<ActionResult<EmployeePatchActivityResponse>> PatchEmployeeActive([FromRoute] int employeeId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
        {
            return Forbid();
        }

        var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId);
        if (employee == null)
        {
            return NotFound();
        }

        employee.Active = true;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.EmployeeActivated,
            $"Admin {currentUser.Email} activated employee {employee.Id}."
        );

        return Ok(new EmployeePatchActivityResponse
        {
            Id = employee.Id,
            Active = employee.Active
        });
    }

    // PATCH /admin/employee/{employeeId}/active/unset
    /// <summary>
    /// Sets an employee as inactive.
    /// </summary>
    /// <param name="employeeId">
    /// Id of Employee to update, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="EmployeePatchActivityResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if Employee with Id not found </item>
    /// </list>
    /// </returns>
    [HttpDelete]
    [Route("employee/{employeeId:int}/active")]
    [Authorize]
    public async Task<ActionResult<EmployeePatchActivityResponse>> PatchEmployeeInactive([FromRoute] int employeeId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
        {
            return Forbid();
        }

        var employee = await _context.Employee.FirstOrDefaultAsync(e => e.Id == employeeId);
        if (employee == null)
        {
            return NotFound();
        }

        employee.Active = false;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.EmployeeDeactivated,
            $"Admin {currentUser.Email} deactivated employee {employee.Id}."
        );

        return Ok(new EmployeePatchActivityResponse
        {
            Id = employee.Id,
            Active = employee.Active
        });
    }


    // PATCH /admin/employee/{employeeId}/active/unset
    /// <summary>
    /// Sets an employee as inactive.
    /// </summary>
    /// <param name="employeeId">
    /// Id of Employee to update, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with <see cref="EmployeePatchActivityResponse"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// <item> HTTP 404 if Employee with Id not found </item>
    /// </list>
    /// </returns>
    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpPost]
    [Route("seed/import")]
    [Authorize]
    public async Task<IActionResult> ImportSeedFile([FromForm] IFormFile file)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
        {
            return Forbid();
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest(new { Message = "No file uploaded." });
        }

        ImportDto? data;

        try
        {
            using var stream = file.OpenReadStream();
            data = await JsonSerializer.DeserializeAsync<ImportDto>(
                stream,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
        catch
        {
            return BadRequest(new { Message = "Invalid JSON file." });
        }

        if (data == null)
        {
            return BadRequest(new { Message = "Invalid seed structure." });
        }

        // BELANGRIJKE VOLGORDE
        await _userImportService.ImportAsync(data.Users);
        await _employeeImportService.ImportAsync(data.Employees);

        return Ok(new
        {
            Message = "Seed import completed successfully.",
            Users = data.Users.Count,
            Employees = data.Employees.Count
        });
    }

    // PATCH /patient/{id}/anonymize
    /// <summary>
    /// Anonymizes a patient and the linked user account.
    /// </summary>
    /// <param name="id">
    /// Id of Patient to anonymize, from route
    /// </param>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 if patient anonymized successfully </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 404 if Patient with Id not found </item>
    /// </list>
    /// </returns>
    [HttpPatch]
    [Route("{id:int}/anonymize")]
    [Authorize]
    public async Task<IActionResult> AnonymizePatient([FromRoute] int id)
    {
        var patient = await _context.Patient
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null || patient.User == null)
            return NotFound();

        var user = patient.User;

        user.FirstName = "VERWIJDERD";
        user.LastName = "VERWIJDERD";
        user.Email = $"deleted_{user.Id}@example.com";
        user.PasswordHash = "onschadelijk";

        patient.DateOfBirth = new DateTime(1900, 1, 1);

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            AuditTypeEnum.PatientAnonymized,
            $"Patient {patient.Id} (UserId={user.Id}) anonymized by admin."
        );

        return Ok(new { Message = "Patient anonymized successfully." });
    }
    
    /// <summary>
    /// Returns all audit trail entries.
    /// </summary>
    /// <returns>
    /// <list type="bullet">
    /// <item> HTTP 200 with a list of <see cref="AuditDto"/> </item>
    /// <item> HTTP 401 if not authenticated </item>
    /// <item> HTTP 403 if current user is not an Admin </item>
    /// </list>
    /// </returns>
    [HttpGet]
    [Route("audit")]
    [Authorize]
    public async Task<ActionResult<List<AuditDto>>> GetAllAudits()
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.All(r => r.Id != (int)UserRoleEnum.Admin))
        {
            return Forbid();
        }

        var audits = await _context.Audit
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AuditDto
            {
                Id = a.Id,
                CreatedAt = a.CreatedAt,
                TypeEnum = a.TypeEnum,
                Details = a.Details
            })
            .ToListAsync();

        return Ok(audits);
    }
}