using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Services;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Services;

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
        // Fetch all roles at once
        var allRoleIds = users.SelectMany(u => u.Roles).Distinct().ToList();
        var rolesDict = await _context.UserRole
            .Where(r => allRoleIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id);

        foreach (var dto in users)
        {
            // Skip if user already exists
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

            // Add roles if they exist
            foreach (var roleId in dto.Roles)
            {
                if (rolesDict.TryGetValue(roleId, out var role))
                {
                    user.Roles.Add(role);
                }
            }

            _context.User.Add(user);
        }

        await _context.SaveChangesAsync();
    }
}