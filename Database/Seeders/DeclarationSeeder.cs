using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO.User;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Database.Seeders;

public class DeclarationsSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        //add own json files here
        { "User", "user.json" },
        { "UserRole", "userRole.json" },
    };

    public DeclarationsSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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
}