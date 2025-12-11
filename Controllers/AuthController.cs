using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Form;
using project_heelmeesters.Server.Models.Interface;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly SchemaDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IAuditService _auditService;

    public AuthController(
        SchemaDbContext schemaDbContext,
        PasswordService passwordService,
        JwtService jwtService,
        IAuditService auditService)
    {
        _context = schemaDbContext;
        _passwordService = passwordService;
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

        // Check if email already exists in ANY user (not just patient)
        if (await _context.User.AnyAsync(u => u.Email == email))
        {
            await _auditService.LogAsync(AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        // Validate GP
        var generalPractitioner = await _context.Employee
            .Include(e => e.Roles)
            .FirstOrDefaultAsync(e =>
                e.Id == dto.GeneralPractitionerId &&
                e.Roles.Any(r => r.Code == "GPAA")
            );

        if (generalPractitioner == null)
            return BadRequest(new { error = "Invalid GP selected." });

        // Validate Insurer
        var insurer = await _context.Insurer
            .FirstOrDefaultAsync(i => i.Id == dto.InsurerId);

        if (insurer == null)
            return BadRequest(new { error = "Invalid Insurer selected." });

        // Build User entity
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
        };

        try
        {
            // STEP 1 — First save user so UserId is generated
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            // STEP 2 — Now create patient with valid UserId
            var patient = new Patient
            {
                DateOfBirth = dto.DateOfBirth,
                UserId = user.Id,                         // NOW VALID
                GeneralPractitionerId = generalPractitioner.Id,
                InsurerId = insurer.Id
            };

            _context.Patient.Add(patient);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(AuditType.Register, $"{email} registered successfully.");

            var token = _jwtService.GenerateToken(user);

            return Created($"/patient/{patient.Id}", new UserAuthenticationResponse
            {
                Id = patient.Id,
                Email = user.Email,
                Token = token
            });
        }
        catch (Exception ex)
        {
            await _auditService.LogAsync(AuditType.FailedRegister, $"Internal server error: {ex.Message}");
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
    public async Task<IActionResult> Register([FromBody] EmployeeRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _context.User.AnyAsync(u => u.Email == email))
        {
            await _auditService.LogAsync(AuditType.FailedRegister, $"{email} was already in use");
            return Conflict(new { error = "Email already in use." });
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
        };

        var role = await _context.EmployeeRole.FirstOrDefaultAsync(r => r.Code == "GPAA");
        var spec = await _context.EmployeeSpecialism.FirstOrDefaultAsync(r => r.Code == "GENR");

        if (role == null || spec == null)
            return StatusCode(500, new { error = "Role or specialization missing" });

        try
        {
            // STEP 1 — Save User (required FK!)
            _context.User.Add(user);
            await _context.SaveChangesAsync(); // user.Id available

            // STEP 2 — Now we can create the employee
            var employee = new Employee
            {
                UserId = user.Id,             // VALID NOW
                BigNumber = dto.BigNumber,
                Roles = new List<EmployeeRole> { role },
                Specializations = new List<EmployeeSpecialism> { spec }
            };

            _context.Employee.Add(employee);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(AuditType.Register, $"{email} registered successfully.");
        }
        catch (Exception ex)
        {
            await _auditService.LogAsync(AuditType.FailedRegister, ex.Message);
            return StatusCode(500, new { error = "Internal server error during attempt to save user/employee." });
        }

        var token = _jwtService.GenerateToken(user);

        return Created($"/employee/{user.Employee!.Id}", new UserAuthenticationResponse
        {
            Id = user.Employee!.Id,
            Email = user.Email,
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
    
        var user = await _context.User.FirstOrDefaultAsync(u => u.Email == email);
    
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