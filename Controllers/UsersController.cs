using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.DTOs;
using project_heelmeesters.Server.Services;

namespace project_heelmeesters.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UsersDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public UsersController(
            UsersDbContext context,
            PasswordService passwordService,
            JwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        // ---------------- REGISTER ----------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { error = "Ongeldige invoer.", details = ModelState });

            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new { error = "Email is verplicht." });

            var normalizedEmail = dto.Email.Trim().ToLower();

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
                return Conflict(new { error = "Email is al in gebruik." });

            var user = new Users
            {
                Email = dto.Email,
                PasswordHash = _passwordService.Hash(dto.Password),
                BirthDate = dto.BirthDate,
                Gender = dto.Gender,
                Role = dto.Role,
                BigNumber = dto.BigNumber,
                Specialisme = dto.Specialisme,
                HuisartsNaam = dto.HuisartsNaam
            };

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Interne serverfout bij opslaan van gebruiker." });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                Token = token
            });
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { error = "Email en wachtwoord zijn verplicht." });

            var normalizedEmail = dto.Email.Trim().ToLower();

            var user = await _context.Users.FirstOrDefaultAsync(
                u => u.Email.ToLower() == normalizedEmail
            );

            // Prevent timing attacks — hash anyway
            if (user == null)
            {
                _passwordService.Hash("fakePassword123!");
                return Unauthorized(new { error = "Ongeldige inloggegevens." });
            }

            if (!_passwordService.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { error = "Ongeldige inloggegevens." });

            var token = _jwtService.GenerateToken(user);

            return Ok(new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                Token = token
            });
        }
    }
}
