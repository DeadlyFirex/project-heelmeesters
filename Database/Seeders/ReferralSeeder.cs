using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class ReferralSeeder :IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Referral;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Referral", "referral.json" }
    };

    public ReferralSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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

        await SeedReferralsAsync(context);
    }

    private async Task SeedReferralsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Referral"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<ReferralDto>>(json) ?? new List<ReferralDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Referral ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Referral NOCHECK CONSTRAINT ALL");
        }

        foreach (var dto in items)
        {
            var exists = await context.Referral.AnyAsync(r => r.Id == dto.Id);
            if (exists)
                continue;

            var CreatedAt = dto.CreatedAt == null ? DateTime.UtcNow : (DateTime)dto.CreatedAt;

            context.Referral.Add(new Referral
            {
                Id = dto.Id,
                TreatmentId = dto.TreatmentId,
                Description =  dto.Description,
                CreatedAt = CreatedAt,
                GeneralPractitionerId =  dto.GeneralPractitionerId,
                PatientId =  dto.PatientId
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Referral WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Referral OFF");
        }
        await transaction.CommitAsync();
    }
}
