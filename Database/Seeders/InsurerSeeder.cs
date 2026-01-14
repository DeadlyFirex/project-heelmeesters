using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class InsurerSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Insurer;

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
        var context = scope.ServiceProvider.GetRequiredService<SchemaDbContext>();

        await context.Database.MigrateAsync();

        await SeedInsurersAsync(context);
    }

    private async Task SeedInsurersAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Insurer"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<InsurerDto>>(json) ?? new List<InsurerDto>();

        foreach (var dto in items)
        {
            var exists = await context.Insurer.AnyAsync(i => i.Email == dto.Email);
            if (exists)
                continue;

            context.Insurer.Add(new Insurer
            {
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
            });
        }
        await context.SaveChangesAsync();
    }
}