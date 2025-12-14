using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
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
        { "UserRole", "userRole.json" }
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
        var context = scope.ServiceProvider.GetRequiredService<SchemaDbContext>();
        
        await context.Database.MigrateAsync();
        
        await SeedUserRolesAsync(context);
        await SeedUserAsync(context);
    }
    
    private async Task SeedUserRolesAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["UserRole"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<UserRole>>(json) ?? new List<UserRole>();

        foreach (var item in items)
        {
            var exists = await context.UserRole.AnyAsync(r => r.Name == item.Name);
            if (exists)
                continue;
            
            context.UserRole.Add(new UserRole
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Code = item.Code,
            });
        }
        await context.SaveChangesAsync();
    }

    private async Task SeedUserAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["User"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<UserDto>>(json) ?? new List<UserDto>();

        foreach (var dto in items)
        {
            var exists = await context.User.AnyAsync(r => r.Id == dto.Id);
            if (exists)
                continue;

            var user = new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserGenderEnum = (UserGenderEnum) dto.Gender,
                PasswordHash = dto.PasswordHash,
            };
            
            // Attach roles by code
            if (dto.Roles.Count > 0)
            {
                var roleEntities = await context.UserRole
                    .Where(r => dto.Roles.Contains(r.Id))
                    .ToListAsync();

                foreach (var role in roleEntities)
                {
                    user.Roles.Add(role);
                }
            }
            context.User.Add(user);
        }
        await context.SaveChangesAsync();
    }
}