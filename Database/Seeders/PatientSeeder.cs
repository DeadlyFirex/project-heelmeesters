using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class PatientSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Patient;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Patient", "patient.json" },
    };

    public PatientSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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

        await SeedPatientsAsync(context);
    }
    
    private async Task SeedPatientsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Patient"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<PatientDto>>(json) ?? new List<PatientDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Patient ON");

        foreach (var dto in items)
        {
            var exists = await context.Patient.AnyAsync(u => u.Id == dto.Id);
            if (exists)
                continue;

            context.Patient.Add(new Patient
            {
	    	    Id = dto.Id,
                DateOfBirth = dto.DateOfBirth,
                UserId = dto.UserId,
                GeneralPractitionerId = dto.GeneralPractitionerId,
                InsurerId = dto.InsurerId,
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Patient OFF");
        await transaction.CommitAsync();
    }
}
