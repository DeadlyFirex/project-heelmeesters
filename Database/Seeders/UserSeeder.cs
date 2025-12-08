using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO.User;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Database.Seeders;

public class UserSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "User", "user.json" },
        { "UserRole", "userRole.json" },
        { "UserSpecialism", "userSpecialism.json" }
    };

    public UserSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
    {
        _serviceProvider = serviceProvider;
        _env = env;
        _basePath = Path.Combine(_env.ContentRootPath, "Database/Data");
    }

    public async Task SeedAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
        
        await context.Database.MigrateAsync();
        
        await SeedUsersSpecialismsAsync(context);
        await SeedUserRolesAsync(context);
        await SeedUsersAsync(context);
    }

    private async Task SeedUserRolesAsync(UsersDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["UserRole"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<UserRole>>(json) ?? new List<UserRole>();

        foreach (var item in items)
        {
            var exists = await context.UserRole.AnyAsync(r => r.Name == item.Name);
            if (!exists)
            {
                context.UserRole.Add(new UserRole
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Code = item.Code,
                    Employee = item.Employee
                });
            }
        }

        await context.SaveChangesAsync();
    }

    private async Task SeedUsersSpecialismsAsync(UsersDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["UserSpecialism"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<UserSpecialism>>(json) ?? new List<UserSpecialism>();

        foreach (var item in items)
        {
            var exists = await context.UserSpecialism.AnyAsync(s => s.Code == item.Code);
            if (!exists)
            {
                context.UserSpecialism.Add(new UserSpecialism
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Code = item.Code
                });
            }
        }

        await context.SaveChangesAsync();
    }
    
    private async Task SeedUsersAsync(UsersDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["User"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<UserDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<UserDto>();

        foreach (var dto in items)
        {
            var exists = await context.User.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                continue;

            var user = new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                PasswordHash = dto.PasswordHash,
                InsurerId = dto.InsurerId,
                BigNumber = dto.BigNumber
            };

            // Attach roles by code
            if (dto.Roles.Count > 0)
            {
                var roleEntities = await context.UserRole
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
                var specEntities = await context.UserSpecialism
                    .Where(s => dto.Specializations.Contains(s.Code))
                    .ToListAsync();

                foreach (var spec in specEntities)
                {
                    user.Specializations.Add(spec);
                }
            }

            context.User.Add(user);
        }

        await context.SaveChangesAsync();
    }
}