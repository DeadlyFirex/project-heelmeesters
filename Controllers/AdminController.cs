using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Extensions;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Response;
using System.Text.Json;
using project_heelmeesters.Server.Models.DTO;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("admin")]
public class AdminController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly IUserImportService _userImportService;
    private readonly IEmployeeImportService _employeeImportService;
    public AdminController(
        SchemaDbContext schemaDbContext,
        IUserImportService userImportService,
        IEmployeeImportService employeeImportService)
    {
        _context = schemaDbContext;
        _userImportService = userImportService;
        _employeeImportService = employeeImportService;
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
    [HttpPatch]
    [Route("user/{userId:int}/role/{roleId:int}")]
    [Authorize]
    public async Task<ActionResult<UserRolePatchResponse>> PatchUserAssignRoleId([FromRoute] int userId, [FromRoute] int roleId)
    {
        var currentUser = await this.GetCurrentUserAsync(_context);
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        
        var user = await _context.User
            .Where(u => u.Id == userId)
            .Include(user => user.Roles)
            .FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {userId} not found." });
        }
        
        var role = await _context.UserRole.Where(r => r.Id == roleId).FirstOrDefaultAsync();
        if (role == null)
        {
            return NotFound(new { Message = $"Role with ID {roleId} not found." });
        }
        
        user.Roles.Add(role);
        await _context.SaveChangesAsync();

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
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        
        var user = await _context.User
            .Where(u => u.Id == userId)
            .Include(user => user.Roles)
            .FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound(new { Message = $"User with ID {userId} not found." });
        }
        
        var role = await _context.UserRole.Where(r => r.Id == roleId).FirstOrDefaultAsync();
        if (role == null)
        {
            return NotFound(new { Message = $"Role with ID {roleId} not found." });
        }
        
        user.Roles.Remove(role);
        await _context.SaveChangesAsync();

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
        
        var user = await _context.Employee
            .Where(u => u.Id == employeeId)
            .Include(user => user.Specializations)
            .FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound(new { Message = $"Employee with ID {employeeId} not found." });
        }
        
        var role = await _context.EmployeeSpecialism.Where(r => r.Id == specialismId).FirstOrDefaultAsync();
        if (role == null)
        {
            return NotFound(new { Message = $"Specialism with ID {specialismId} not found." });
        }
        
        user.Specializations.Add(role);
        await _context.SaveChangesAsync();

        return Ok(new EmployeeSpecialismPatchResponse 
        {
            Id = user.Id,
            Specializations = user.Specializations.Select(r => r.Code).ToList()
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
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        
        var user = await _context.Employee
            .Where(u => u.Id == employeeId)
            .Include(user => user.Specializations)
            .FirstOrDefaultAsync();
        if (user == null)
        {
            return NotFound(new { Message = $"Employee with ID {employeeId} not found." });
        }
        
        var role = await _context.EmployeeSpecialism.Where(r => r.Id == specialismId).FirstOrDefaultAsync();
        if (role == null)
        {
            return NotFound(new { Message = $"Specialism with ID {specialismId} not found." });
        }
        
        user.Specializations.Remove(role);
        await _context.SaveChangesAsync();

        return Ok(new EmployeeSpecialismPatchResponse 
        {
            Id = user.Id,
            Specializations = user.Specializations.Select(r => r.Code).ToList()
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
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        
        var employee = await _context.Employee
            .Where(u => u.Id == employeeId)
            .FirstOrDefaultAsync();
        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {employeeId} not found." });
        }

        employee.Active = true;
        await _context.SaveChangesAsync();

        return Ok(new EmployeePatchActivityResponse() 
        {
            Id = employee.Id,
            Active = employee.Active,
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
        if (currentUser == null || currentUser.Roles.Any(r => r.Id != (int) UserRoleEnum.Admin))
        {
            return Forbid();
        }
        
        var employee = await _context.Employee
            .Where(u => u.Id == employeeId)
            .FirstOrDefaultAsync();
        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {employeeId} not found." });
        }

        employee.Active = false;
        await _context.SaveChangesAsync();

        return Ok(new EmployeePatchActivityResponse() 
        {
            Id = employee.Id,
            Active = employee.Active,
        });
    }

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
    [HttpPatch]
    [Route("{id:int}/anonymize")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AnonymizePatient([FromRoute] int id)
    {
        var patient = await _context.Patient
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null || patient.User == null)
            return NotFound(new { Message = $"Patient with ID {id} not found." });

        // --- Anonimiseer User ---
        var user = patient.User;
        user.FirstName = "VERWIJDERD";
        user.LastName = "VERWIJDERD";
        user.Email = $"deleted_{user.Id}@example.com";
        
        // Optioneel: reset wachtwoord / verwijder inlogvelden
        user.PasswordHash = "onschadelijkwachtwoord123";
        // user.PasswordSalt = null;

        // --- Anonimiseer Patient ---
        patient.DateOfBirth = new DateTime(1900, 1, 1); // placeholder datum

        await _context.SaveChangesAsync();

        return Ok(new { Message = $"Patient with ID {id} and associated User has been anonymized." });
    }
}