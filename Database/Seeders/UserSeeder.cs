using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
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
        
        await SeedUserAsync(context);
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
            
            context.User.Add(new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Gender = dto.Gender,
                PasswordHash = dto.PasswordHash,
            });
        }
        await context.SaveChangesAsync();
    }
}