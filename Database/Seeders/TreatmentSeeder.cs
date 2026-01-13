using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class TreatmentSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Treatment;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Treatment", "treatment.json" }
    };

    public TreatmentSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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

        await SeedTreatmentsAsync(context);
    }

    private async Task SeedTreatmentsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Treatment"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<TreatmentDto>>(json) ?? new List<TreatmentDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Treatment ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Treatment NOCHECK CONSTRAINT ALL");
        }

        foreach (var dto in items)
        {
            var exists = await context.Treatment.AnyAsync(t => t.Id == dto.Id);
            if (exists)
                continue;
            
            context.Treatment.Add(new Treatment
            {
                Id = dto.Id,
                Code = dto.Code,
                SpecialismId = dto.SpecialismId,
                Description = dto.Description,
                Duration = dto.Duration,
                Cost = dto.Cost
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Treatment WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Treatment OFF");
        }
        await transaction.CommitAsync();
    }
}
