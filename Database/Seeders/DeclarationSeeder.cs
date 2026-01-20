using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class DeclarationSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Declaration;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Declaration", "declaration.json" },
        { "DeclarationLine", "declarationLine.json" }
    };

    public DeclarationSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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

        await SeedDeclarationsAsync(context);
        await SeedDeclarationLinesAsync(context);
    }

    private async Task SeedDeclarationsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Declaration"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<Declaration>>(json) ?? new List<Declaration>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Declaration ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Declaration NOCHECK CONSTRAINT ALL");
        }

        foreach (var dto in items)
        {
            var exists = await context.Declaration.AnyAsync(r => r.Id == dto.Id);
            if (exists)
                continue;
            
            context.Declaration.Add(new Declaration
            {
                Id = dto.Id,
                PatientId = dto.PatientId,
                AppointmentId = dto.AppointmentId,
                SpecialistId = dto.SpecialistId,
                InsurerId = dto.InsurerId,
                CreatedAt = DateTime.UtcNow,
                SubmittedAt = dto.SubmittedAt
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Declaration WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Declaration OFF");
        }
        await transaction.CommitAsync();
    }

        private async Task SeedDeclarationLinesAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["DeclarationLine"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<DeclarationLine>>(json) ?? new List<DeclarationLine>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.DeclarationLine ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE DeclarationLine NOCHECK CONSTRAINT ALL");
        }

        foreach (var dto in items)
        {
            var exists = await context.DeclarationLine.AnyAsync(l => l.Id == dto.Id);
            if (exists)
                continue;
            
            context.DeclarationLine.Add(new DeclarationLine
            {
                Id = dto.Id,
                TreatmentId = dto.TreatmentId,
                DeclarationId = dto.DeclarationId,
                Description = dto.Description,
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE DeclarationLine WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.DeclarationLine OFF");
        }
        await transaction.CommitAsync();
    }
}