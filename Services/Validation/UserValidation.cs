using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.DTOs;

namespace project_heelmeesters.Server.Services.Validation
{
    // ---------------- Interface ----------------
    public interface IUserValidationService
    {
        Task ValidateNewUserAsync(RegisterDto dto);
    }

    // ---------------- Implementatie ----------------
    public class UserValidationService : IUserValidationService
    {
        private readonly UsersDbContext _context;

        public UserValidationService(UsersDbContext context)
        {
            _context = context;
        }

        public async Task ValidateNewUserAsync(RegisterDto dto)
        {
            // Email uniek
            var normalizedEmail = dto.Email.Trim().ToLower();
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
                throw new ValidationException("Email is al in gebruik.");

            // Role validatie
            var allowedRoles = new[] { "patient", "doctor", "admin" };
            if (!allowedRoles.Contains(dto.Role.ToLower()))
                throw new ValidationException("Ongeldige rol opgegeven.");

            // BIG verplicht voor artsen
            if (dto.Role.ToLower() == "doctor" && string.IsNullOrWhiteSpace(dto.BigNumber))
                throw new ValidationException("BIG-nummer is verplicht voor artsen.");

            // Leeftijd check (optioneel)
            if (dto.BirthDate.HasValue && dto.BirthDate.Value > DateTime.UtcNow.AddYears(-16))
                throw new ValidationException("Gebruiker moet minimaal 16 jaar oud zijn.");
        }
    }
}
