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
    private readonly PatientsDbContext _patientsDbContext;
    private readonly EmployeesDbContext _employeesDbContext;
    private readonly InsurersDbContext _insurersDbContext;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IAuditService _auditService;

    public AuthController(
        PatientsDbContext patientsDbContext,
        EmployeesDbContext employeesDbContext,
        InsurersDbContext insurersDbContext,
        PasswordService passwordService,
        JwtService jwtService,
        IAuditService auditService)
    {
        _patientsDbContext = patientsDbContext;
        _employeesDbContext = employeesDbContext;
        _passwordService = passwordService;
        _insurersDbContext = insurersDbContext;
        _jwtService = jwtService;
        _auditService = auditService;
    }

    /// <summary>
    /// Registers a new patient user.
    /// </summary>
    /// <param name="dto">The patient registration form containing first name, last name, email, password, gender, date of birth, and optional general practitioner ID.</param>
    /// <returns>HTTP 200 with authentication token if successful; HTTP 409 if email already exists; HTTP 400 if invalid general practitioner; HTTP 500 on internal errors.</returns>
    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> Register([FromBody] PatientRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _patientsDbContext.Patient.AnyAsync(u => u.Email.ToLower() == email))
        {
            await _auditService.LogAsync(null, AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        // Check for existing GP
        var generalPractitioner = await _employeesDbContext.Employee
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == dto.GeneralPractitionerId && u.Roles.Any(r => r.Code == "GPAA"));

        if (generalPractitioner == null)
        {
            return BadRequest(new { error = "Invalid GP selected." });
        }
        
        // Check for existing Insurer
        var insurer = await _insurersDbContext.Insurer
            .FirstOrDefaultAsync(u => u.Id == dto.InsurerId);

        if (insurer == null)
        {
            return BadRequest(new { error = "Invalid Insurer selected." });
        }
        

        var patient = new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            PasswordHash = _passwordService.Hash(dto.Password),
            GeneralPractitionerId = generalPractitioner.Id,
            InsurerId = insurer.Id,
        };

        try
        {
            // add user to db and add audit trail
            _patientsDbContext.Patient.Add(patient);
            await _patientsDbContext.SaveChangesAsync();
            await _auditService.LogAsync(patient.Id, AuditType.Register, $"{email} registered successfully.");
        }
        catch (Exception)
        {
            // log failed register in audit trail
            await _auditService.LogAsync(null, AuditType.FailedRegister, "Internal server error during registration attempt.");
            return StatusCode(500, new { error = "Internal server error during attempt to save the user." });
        }

        var token = _jwtService.GenerateToken(patient);

        return Ok(new UserAuthenticationResponse
        {
            Id = patient.Id,
            Email = patient.Email,
            Token = token
        });
    }

    /// <summary>
    /// Registers a new employee user.
    /// </summary>
    /// <param name="dto">The employee registration form containing first name, last name, email, password, gender, and BIG number.</param>
    /// <returns>HTTP 200 with authentication token if successful; HTTP 409 if email already exists; HTTP 500 on internal errors.</returns>
    // POST /auth/register
    [HttpPost]
    [Route("employee/register")]
    public async Task<IActionResult> Register([FromBody] EmployeeRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        //previously StringComparison.CurrentCultureIgnoreCase was used but it caused issues with frontend
        if (await _employeesDbContext.Employee.AnyAsync(u => u.Email.ToLower() == email))
        {
            await _auditService.LogAsync(null, AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
            Roles = new List<EmployeeRole>() {_employeesDbContext.EmployeeRole.FirstOrDefault(r => r.Code == "GPAA")!},
            Specializations = new List<EmployeeSpecialism>() {_employeesDbContext.EmployeeSpecialism.FirstOrDefault(r => r.Code == "GENR")!},
            BigNumber = dto.BigNumber
        };

        try
        {
            _employeesDbContext.Employee.Add(employee);
            await _employeesDbContext.SaveChangesAsync();
            await _auditService.LogAsync(employee.Id, AuditType.Register, $"{email} registered successfully.");
        }
        catch (Exception)
        {
            await _auditService.LogAsync(null, AuditType.FailedRegister, "Internal server error during registration attempt.");
            return StatusCode(500, new
            {
                error = "Internal server error during attempt to save the user."
            });
        }

        var token = _jwtService.GenerateToken(employee);

        return Ok(new UserAuthenticationResponse
        {
            Id = employee.Id,
            Email = employee.Email,
            Token = token
        });
    }

    /// <summary>
    /// Logs in a user with email and password.
    /// </summary>
    /// <param name="response">The login form containing email and password.</param>
    /// <returns>HTTP 200 with authentication token if login succeeds; HTTP 401 if login fails.</returns>
    // POST /auth/login
    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginForm response)
    {
        var email = response.Email.Trim().ToLower();

        var patient = await _patientsDbContext.Patient.FirstOrDefaultAsync
            (u => u.Email.ToLower() == email);
        var employee = await _employeesDbContext.Employee.FirstOrDefaultAsync
            (u => u.Email.ToLower() == email);

        if (patient == null && employee == null || !_passwordService.Verify(response.Password, patient.PasswordHash) 
                                                || !_passwordService.Verify(response.Password, employee.PasswordHash))
        {
            await _auditService.LogAsync(patient?.Id, AuditType.FailedLogin, $"{email} has failed to login.");
            return Unauthorized( new { error = "Invalid login details." } );
        }

        var token = _jwtService.GenerateToken(patient);
        await _auditService.LogAsync(patient.Id, AuditType.Login, $"{email} has successfully logged in.");

        return Ok(new UserAuthenticationResponse
        {
            Id = patient.Id,
            Email = patient.Email,
            Token = token
        });
    }
}