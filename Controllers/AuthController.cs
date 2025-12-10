using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UsersDbContext _usersDbContext;
    private readonly PatientsDbContext _patientsDbContext;
    private readonly EmployeesDbContext _employeesDbContext;
    private readonly InsurersDbContext _insurersDbContext;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IAuditService _auditService;

    public AuthController(
        UsersDbContext usersDbContext,
        PatientsDbContext patientsDbContext,
        EmployeesDbContext employeesDbContext,
        InsurersDbContext insurersDbContext,
        PasswordService passwordService,
        JwtService jwtService,
        IAuditService auditService)
    {
        _usersDbContext = usersDbContext;
        _patientsDbContext = patientsDbContext;
        _employeesDbContext = employeesDbContext;
        _passwordService = passwordService;
        _insurersDbContext = insurersDbContext;
        _jwtService = jwtService;
        _auditService = auditService;
    }
    
    // POST /auth/register
    /// <summary>
    /// Registers a new patient user.
    /// </summary>
    /// <param name="dto">
    /// Object of Class <see cref="PatientRegisterForm"/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 201 with authentication token </item> 
    ///   <item> HTTP 400 on invalid form </item>
    ///   <item> HTTP 409 on invalid, existing data </item> 
    ///   <item> HTTP 500 on internal errors </item> 
    ///   </list>
    /// </returns>
    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> Register([FromBody] PatientRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _patientsDbContext.Patient.AnyAsync(u => u.User!.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)))
        {
            await _auditService.LogAsync(AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        // Check for existing GP
        var generalPractitioner = await _employeesDbContext.Employee
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == dto.GeneralPractitionerId && u.Roles.Any(r => r.Code == "GPAA"));
        if (generalPractitioner == null)
            return BadRequest(new { error = "Invalid GP selected." });
        
        // Check for existing Insurer
        var insurer = await _insurersDbContext.Insurer
            .FirstOrDefaultAsync(u => u.Id == dto.InsurerId);
        if (insurer == null)
            return BadRequest(new { error = "Invalid Insurer selected." });

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
        };
        
        var patient = new Patient
        {
            DateOfBirth = dto.DateOfBirth,
            UserId = user.Id,
            GeneralPractitionerId = generalPractitioner.Id,
            InsurerId = insurer.Id,
        };

        try
        {
            _usersDbContext.User.Add(user);
            _patientsDbContext.Patient.Add(patient);
            await _usersDbContext.SaveChangesAsync();
            await _patientsDbContext.SaveChangesAsync();
            await _auditService.LogAsync(AuditType.Register, $"{email} registered successfully.");
        }
        catch (Exception)
        {
            await _auditService.LogAsync(AuditType.FailedRegister, "Internal server error during registration attempt.");
            return StatusCode(500, new { error = "Internal server error during attempt to save the user." });
        }

        var token = _jwtService.GenerateToken(user);

        return Created($"/patient/{patient.Id}", new UserAuthenticationResponse
        {
            Id = patient.Id,
            Email = patient.User!.Email,
            Token = token
        });
    }

    // POST /auth/employee/register
    /// <summary>
    /// Registers a new employee user.
    /// </summary>
    /// <param name="dto">
    /// Object of Class <see cref="EmployeeRegisterForm"/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 201 with authentication token </item> 
    ///   <item> HTTP 400 on invalid form </item>
    ///   <item> HTTP 409 on invalid, existing data </item> 
    ///   <item> HTTP 500 on internal errors </item> 
    ///   </list>
    /// </returns>
    [HttpPost]
    [Route("employee/register")]
    public async Task<IActionResult> Register([FromBody] EmployeeRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();
        
        if (await _employeesDbContext.Employee.AnyAsync(u => u.User!.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)))
        {
            await _auditService.LogAsync(AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }
        
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
        };
        
        var employee = new Employee
        {
            UserId = user.Id,
            Roles = new List<EmployeeRole>() {_employeesDbContext.EmployeeRole.FirstOrDefault(r => r.Code == "GPAA")!},
            Specializations = new List<EmployeeSpecialism>() {_employeesDbContext.EmployeeSpecialism.FirstOrDefault(r => r.Code == "GENR")!},
            BigNumber = dto.BigNumber
        };

        try
        {
            _usersDbContext.User.Add(user);
            _employeesDbContext.Employee.Add(employee);
            await _usersDbContext.SaveChangesAsync();
            await _employeesDbContext.SaveChangesAsync();
            await _auditService.LogAsync(AuditType.Register, $"{email} registered successfully.");
        }
        catch (Exception)
        {
            await _auditService.LogAsync(AuditType.FailedRegister, "Internal server error during registration attempt.");
            return StatusCode(500, new { error = "Internal server error during attempt to save the user." });
        }

        var token = _jwtService.GenerateToken(user);

        return Created($"/employee/{employee.Id}", new UserAuthenticationResponse
        {
            Id = employee.Id,
            Email = employee.User!.Email,
            Token = token
        });
    }
    
    // POST /auth/login
    /// <summary>
    /// Login a user (patient or employee).
    /// </summary>
    /// <param name="form">
    /// Object of Class <see cref="UserLoginForm"/>
    /// </param>
    /// <returns>
    ///   <list type="bullet">
    ///   <item> HTTP 201 with authentication token </item> 
    ///   <item> HTTP 400 on invalid form </item>
    ///   </list>
    /// </returns>
    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginForm form)
    {
        var email = form.Email.Trim().ToLower();
    
        var user = await _usersDbContext.User.FirstOrDefaultAsync(u => u.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));
    
        if (user == null || !_passwordService.Verify(form.Password, user.PasswordHash))
        {
            await _auditService.LogAsync(AuditType.FailedLogin, $"{email} has failed to login.");
            return Unauthorized(new { error = "Invalid login details." });
        }

        var token = _jwtService.GenerateToken(user);
        await _auditService.LogAsync(AuditType.Login, $"{email} has successfully logged in.");
    
        return Ok(new UserAuthenticationResponse
        {
            Id = user.Id,
            Email = user.Email,
            Token = token
        });
    }
}