using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO.User;
using project_heelmeesters.Server.Models.Response;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers;

[ApiController]
[Route("users")]
public class UserController : ControllerBase
{
    private readonly UsersDbContext _context;
    private readonly PasswordService _passwordService;

    public UserController(
        UsersDbContext context, 
        PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    // GET /users/all
    [HttpGet]
    [Route("all")]

    public async Task<ActionResult<IEnumerable<UserFetchResponse>>> GetUsers()
    {
        var users = await _context.User
            .Select(u => new UserFetchResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName =  u.LastName,
                Email = u.Email,
                Gender = u.Gender,
                DateOfBirth = u.DateOfBirth,
                Roles = u.Roles.Select(r => r.Code).ToList(),
                Specializations = u.Specializations.Select(s => s.Code).ToList(),
                BigNumber = u.BigNumber
            })
            .ToListAsync();

        return Ok(users);
    }
        
    // POST /users/add
    [HttpPost("add")]
    [Authorize]
    public async Task<IActionResult> Register([FromBody] UserDto dto)
    {
        if (await _context.User.AnyAsync(u => u.Email.Equals(dto.Email.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            return Conflict(new { error = "Email already in use." });
            
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName =  dto.LastName,
            Email = dto.Email,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            PasswordHash = _passwordService.Hash(dto.PasswordHash),
            BigNumber = dto.BigNumber
        };

        // Attach roles by code
        if (dto.Roles.Count > 0)
        {
            var roleEntities = await _context.UserRole
                .Where(r => dto.Roles.Contains(r.Code))
                .ToListAsync();

            foreach (var role in roleEntities)
            {
                user.Roles.Add(role);
            }
        }

        // Attach specialisms by code
        if (dto.Specializations.Count > 0)
        {
            var specEntities = await _context.UserSpecialism
                .Where(s => dto.Specializations.Contains(s.Code))
                .ToListAsync();

            foreach (var spec in specEntities)
            {
                user.Specializations.Add(spec);
            }
        }

        try
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                error = "Internal server error during attempt to save the user."
            });
        }

        return Ok();
    }
    [HttpGet("GeneralPractitioner")]
    public async Task<IActionResult> GetGeneralPractitioner()
    {
        var GeneralPractitioner = await _context.User
            .Where(u => u.Roles.Any(r => r.Code == "GPAA")) // only GeneralPractitioners
            .Select(u => new { u.Id, Name = u.FirstName + " " + u.LastName })
            .ToListAsync();

        return Ok(GeneralPractitioner);
    }
}