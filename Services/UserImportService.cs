using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Services;

public interface IUserImportService
{
    Task ImportAsync(IEnumerable<UserSeedDto> users);
}

public class UserImportService : IUserImportService
{
    private readonly SchemaDbContext _context;
    private readonly PasswordService _passwordService;

    public UserImportService(SchemaDbContext context, PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task ImportAsync(IEnumerable<UserSeedDto> users)
    {
        foreach (var dto in users)
        {
            // Controleer of gebruiker al bestaat op Email
            if (await _context.User.AnyAsync(u => u.Email == dto.Email))
                continue;

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Gender = (UserGenderEnum)dto.Gender,
                PasswordHash = _passwordService.Hash(dto.Password)
            };

            if (dto.Roles.Count > 0)
            {
                var roles = await _context.UserRole
                    .Where(r => dto.Roles.Contains(r.Id))
                    .ToListAsync();

                foreach (var role in roles)
                    user.Roles.Add(role);
            }

            _context.User.Add(user);
        }

        await _context.SaveChangesAsync();
    }
}