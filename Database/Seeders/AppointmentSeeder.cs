using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class AppointmentSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Appointment;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Appointments", "appointment.json" }
    };

    public AppointmentSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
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
        
        await SeedAppointmentsAsync(context);
    }

    private async Task SeedAppointmentsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Appointments"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<AppointmentDto>>(json) ?? new List<AppointmentDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Appointment ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Appointment NOCHECK CONSTRAINT ALL");
        }

        foreach (var dto in items)
        {
            // Check if appointment already exists
            var exists = await context.Appointment.AnyAsync(a => a.Id == dto.Id);
            if (exists)
                continue;

            context.Appointment.Add(new Appointment
            {
                Id = dto.Id,
                PatientId = dto.PatientId,
                SpecialistId = dto.SpecialistId,
                ReferralId = dto.ReferralId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Remark = dto.Remark,
                Result = dto.Result
            });
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Appointment WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Appointment OFF");
        }
        await transaction.CommitAsync();
    }
}