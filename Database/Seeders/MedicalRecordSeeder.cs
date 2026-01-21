using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class MedicalRecordSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.MedicalRecord;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "MedicalRecord", "medicalRecord.json" }
    };

    public MedicalRecordSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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

        await SeedMedicalRecordsAsync(context);
    }

    private async Task SeedMedicalRecordsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["MedicalRecord"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<MedicalRecordDto>>(json) ?? new List<MedicalRecordDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.MedicalRecord ON");

        foreach (var dto in items)
        {
            var exists = await context.MedicalRecord.AnyAsync(mr => mr.Id == dto.Id);
            if (exists)
                continue;

            context.MedicalRecord.Add(new MedicalRecord
            {
                Id = dto.Id,
                PatientId = dto.PatientId,
                EmployeeId = dto.EmployeeId,
                CreatedAt = dto.CreatedAt,
                Diagnoses = dto.Diagnoses,
                MedicalReports = dto.MedicalReports,
                Description = dto.Description
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.MedicalRecord OFF");
        await transaction.CommitAsync();
    }
}

