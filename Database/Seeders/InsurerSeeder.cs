using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Models.DTO.Insurer;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Database.Seeders;

public class InsurerSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Insurer", "insurer.json" },
    };

    public InsurerSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
    {
        _serviceProvider = serviceProvider;
        _env = env;
        _basePath = Path.Combine(_env.ContentRootPath, "Database/Data");
    }

    public async Task SeedAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<InsurersDbContext>();
        var userContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        await context.Database.MigrateAsync();

        await SeedInsurersAsync(context, userContext);
    }


    private async Task SeedInsurersAsync(InsurersDbContext context, UsersDbContext userContext)
    {
        var path = Path.Combine(_basePath, _basePaths["Insurer"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<InsurerDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<InsurerDto>();

        foreach (var dto in items)
        {
            var exists = await context.Insurer.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                continue;

            var insurer = new Insurer
            {
                Id = dto.Id,
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
            };

            // Attatch users by Id
            if (dto.Users.Count > 0)
            {
                var userEntities = await userContext.User
                    .Where(u => dto.Users.Contains(u.Id.ToString()))
                    .ToListAsync();

                foreach (var user in userEntities)
                {
                    insurer.Users.Add(user);
                }
            }

            context.Insurer.Add(insurer);
        }

        await context.SaveChangesAsync();
    }
}