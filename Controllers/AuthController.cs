using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;
using System.Data;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IAuditService _auditService;
    private readonly IHostEnvironment _env;

    public AuthController(
        SchemaDbContext schemaDbContext,
        PasswordService passwordService,
        JwtService jwtService,
        IAuditService auditService,
        IHostEnvironment env)
    {
        _context = schemaDbContext;
        _passwordService = passwordService;
        _jwtService = jwtService;
        _auditService = auditService;
        _env = env;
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
    public async Task<ActionResult<UserAuthenticationResponse>> Register([FromBody] PatientRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        // Check if email already exists in ANY user (not just patient)
        if (await _context.User.AnyAsync(u => u.Email == email))
        {
            await _auditService.LogAsync(AuditTypeEnum.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        // Validate GP
        var generalPractitioner = await _context.User
            .Include(e => e.Roles)
            .FirstOrDefaultAsync(e =>
                e.Id == dto.GeneralPractitionerId &&
                e.Roles.Any(r => r.Id == (int) UserRoleEnum.Gp)
            );
        if (generalPractitioner == null)
            return BadRequest(new { error = "Invalid GP selected." });

        // Validate Insurer
        var insurer = await _context.Insurer
            .FirstOrDefaultAsync(i => i.Id == dto.InsurerId);
        if (insurer == null)
            return BadRequest(new { error = "Invalid Insurer selected." });

        var role = await _context.UserRole.FirstOrDefaultAsync(r => r.Id == (int)UserRoleEnum.Patient);

        if (role == null)
            return StatusCode(500, new { error = "Role is missing" });

        // Build User entity
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = email,
            Gender = (UserGenderEnum)dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
            Roles = new HashSet<UserRole> { role }
        };

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            var patient = new Patient
            {
                Id = user.Id,
                DateOfBirth = dto.DateOfBirth,
                UserId = user.Id,
                GeneralPractitionerId = generalPractitioner.Id,
                InsurerId = insurer.Id
            };

            if (_env.IsProduction()) await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Patient ON");

            _context.Patient.Add(patient);
            await _context.SaveChangesAsync();

            if (_env.IsProduction()) await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Patient OFF");

            await transaction.CommitAsync();

            await _auditService.LogAsync(AuditTypeEnum.Register, $"{email} registered successfully.");

            var token = _jwtService.GenerateToken(user);

            return Created($"/patient/{patient.Id}", new UserAuthenticationResponse
            {
                Id = patient.Id,
                Email = user.Email,
                Roles = user.Roles.Select(r => r.Code).ToList(),
                Token = token
            });
        }
        catch (Exception ex)
        {
            await _auditService.LogAsync(AuditTypeEnum.FailedRegister, $"Internal server error: {ex.Message}");
            return StatusCode(500, new { error = "Internal server error during registration attempt." });
        }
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
    public async Task<ActionResult<UserAuthenticationResponse>> Register([FromBody] EmployeeRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _context.User.AnyAsync(u => u.Email == email))
        {
            await _auditService.LogAsync(AuditTypeEnum.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        var role = await _context.UserRole.FirstOrDefaultAsync(r => r.Id == (int)UserRoleEnum.Gp);
        var spec = await _context.EmployeeSpecialism.FirstOrDefaultAsync(r => r.Id == (int)EmployeeSpecialismEnum.GeneralCare);

        if (role == null || spec == null)
            return StatusCode(500, new { error = "Role or specialization missing" });

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = email,
            Gender = (UserGenderEnum)dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
            Roles = new HashSet<UserRole> { role }
        };

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            var employee = new Employee
            {
                Id = user.Id,
                UserId = user.Id,
                BigNumber = dto.BigNumber,
                Specializations = new HashSet<EmployeeSpecialism> { spec },
                Active = true,
            };

            if (_env.IsProduction()) await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Employee ON");

            _context.Employee.Add(employee);
            await _context.SaveChangesAsync();

            if (_env.IsProduction()) await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Employee OFF");

            await transaction.CommitAsync();

            await _auditService.LogAsync(AuditTypeEnum.Register, $"{email} registered successfully.");
        }
        catch (Exception ex)
        {
            await _auditService.LogAsync(AuditTypeEnum.FailedRegister, ex.Message);
            return StatusCode(500, new { error = "Internal server error during attempt to save user/employee." });
        }

        var token = _jwtService.GenerateToken(user);

        return Created($"/employee/{user.Employee!.Id}", new UserAuthenticationResponse
        {
            Id = user.Employee!.Id,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Code).ToList(),
            Token = token,
            Active = true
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
    public async Task<ActionResult<UserAuthenticationResponse>> Login([FromBody] UserLoginForm form)
    {
        var email = form.Email.Trim().ToLower();
        var user = await _context.User.Include(user => user.Roles).FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !_passwordService.Verify(form.Password, user.PasswordHash))
        {
            await _auditService.LogAsync(AuditTypeEnum.FailedLogin, $"{email} has failed to login.");
            return Unauthorized(new { error = "Invalid login details." });
        }

        var token = _jwtService.GenerateToken(user);

        // Bepaal active status
        bool isActive = true;
        var employee = await _context.Employee.FirstOrDefaultAsync(e => e.UserId == user.Id);
        if (employee != null)
            isActive = employee.Active;

        await _auditService.LogAsync(AuditTypeEnum.Login, $"{email} has successfully logged in.");
        
        return Ok(new UserAuthenticationResponse
        {
            Id = user.Id,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.Code).ToList(),
            Token = token,
            Active = isActive
        });
    }
}