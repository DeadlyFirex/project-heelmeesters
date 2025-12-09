using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Form.Employee;
using project_heelmeesters.Server.Models.Form.User;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UsersDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly IAuditService _auditService;

    public AuthController(
        UsersDbContext context,
        PasswordService passwordService,
        JwtService jwtService,
        IAuditService auditService)
    {
        _context = context;
        _passwordService = passwordService;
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
    public async Task<IActionResult> Register([FromBody] UserRegisterForm dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _context.User.AnyAsync(u => u.Email.ToLower() == email))
        {
            await _auditService.LogAsync(null, "Register_Failed", "User", email, "Email already in use.");
            return Conflict(new { error = "Email already in use." });
        }

        // optional GeneralPractitioner validation
        User? huisarts = null;
        if (dto.GeneralPracticerId.HasValue)
        {
            huisarts = await _context.User
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == dto.GeneralPracticerId.Value && u.Roles.Any(r => r.Code == "GPAA"));

            if (huisarts == null)
            {
                return BadRequest(new { error = "Invalid huisarts selected." });
            }
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            PasswordHash = _passwordService.Hash(dto.Password),
            Roles = new List<UserRole>() { _context.UserRole.FirstOrDefault(r => r.Code == "PAIT")! },
            Specializations = new List<UserSpecialism>(),
            GeneralPracticer = huisarts // relation to GeneralPractitioner
        };

        try
        {
            // add user to db and add audit trail
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            await _auditService.LogAsync(user.Id, "Register_Success", "User", email, "User registered successfully.");
        }
        catch (Exception)
        {
            // log failed register in audit trail
            await _auditService.LogAsync(null, "Register_Failed", "User", email, "Internal server error during registration attempt.");
            return StatusCode(500, new { error = "Internal server error during attempt to save the user." });
        }

        var token = _jwtService.GenerateToken(user);

        return Ok(new UserAuthenticationResponse
        {
            Id = user.Id,
            Email = user.Email,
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
        if (await _context.User.AnyAsync(u => u.Email.ToLower() == email))
        {
            await _auditService.LogAsync(null, "Register_Failed", "User", email, "Email already in use.");
            return Conflict(new { error = "Email already in use." });
        }
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            PasswordHash = _passwordService.Hash(dto.Password),
            Roles = new List<UserRole>() {_context.UserRole.FirstOrDefault(r => r.Code == "GPAA")!},
            Specializations = new List<UserSpecialism>() {_context.UserSpecialism.FirstOrDefault(r => r.Code == "GENR")!},
            BigNumber = dto.BigNumber
        };

        try
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(user.Id, "Register_Success", "User", email, "Employee registered successfully.");
        }
        catch (Exception)
        {
            await _auditService.LogAsync(null, "Register_Failed", "User", email, "Internal server error during employee registration attempt.");
            return StatusCode(500, new
            {
                error = "Internal server error during attempt to save the user."
            });
        }

        var token = _jwtService.GenerateToken(user);

        return Ok(new UserAuthenticationResponse
        {
            Id = user.Id,
            Email = user.Email,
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

        var user = await _context.User.Include(user => user.Roles).FirstOrDefaultAsync
            (u => u.Email.ToLower() == email);

        if (user == null || string.IsNullOrEmpty(user.PasswordHash) ||
            !_passwordService.Verify(response.Password, user.PasswordHash))
        {
            await _auditService.LogAsync(user?.Id, "Login_Failed", "User", email, "Invalid login attempt.");
            return Unauthorized( new { error = "Invalid login details." } );
        }

        var token = _jwtService.GenerateToken(user);

        await _auditService.LogAsync(user.Id, "Login_Success", "User", email, "User logged in successfully.");

        return Ok(new UserAuthenticationResponse
        {
            Id = user.Id,
            Email = user.Email,
            Token = token
        });
    }
}