using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class DeclarationsSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Declaration", "declaration.json" },
        {"DeclarationLine" , "declarationLine.json" }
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
        var context = scope.ServiceProvider.GetRequiredService<DeclarationsDbContext>();

        await context.Database.MigrateAsync();

        await SeedDeclarationLinesAsync(context);
        await SeedDeclarationsAsync(context);
    }

    private async Task SeedDeclarationsAsync(DeclarationsDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Declaration"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<Declaration>>(json) ?? new List<Declaration>();

        foreach (var item in items)
        {
            var exists = await context.Declaration.AnyAsync(r => r.Id == item.Id);
            if (!exists)
            {
                context.Declaration.Add(new Declaration
                {
                    Id = item.Id,
                    PatientId = item.PatientId,
                    AppointmentId = item.AppointmentId,
                    SpecialistId = item.SpecialistId,
                    InsurerId = item.InsurerId,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await context.SaveChangesAsync();
    }

        private async Task SeedDeclarationLinesAsync(DeclarationsDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["DeclarationLine"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<DeclarationLine>>(json) ?? new List<DeclarationLine>();

        foreach (var item in items)
        {
            var exists = await context.DeclarationLine.AnyAsync(l => l.Id == item.Id);
            if (!exists)
            {
                context.DeclarationLine.Add(new DeclarationLine
                {
                    Id = item.Id,
                    DeclarationId = item.DeclarationId,
                    TreatmentCode = item.TreatmentCode,
                    Description = item.Description,
                    TreatmentCost = item.TreatmentCost
                });
            }

            
        }

        await context.SaveChangesAsync();
    }
}