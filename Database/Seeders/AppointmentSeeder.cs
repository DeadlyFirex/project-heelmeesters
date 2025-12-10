using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Database.Seeders;

public class AppointmentSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Appointments", "appointments.json" }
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
        var context = scope.ServiceProvider.GetRequiredService<AppointmentsDbContext>();
        
        await context.Database.MigrateAsync();
        
        await SeedAppointmentsAsync(context);
    }

    private async Task SeedAppointmentsAsync(AppointmentsDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Appointments"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<AppointmentDto>>(json) ?? new List<AppointmentDto>();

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
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
<<<<<<< HEAD
                Remark = dto.Remark,
                Result = dto.Result
            };

            context.Appointments.Add(appointment);
=======
                Remark = dto.Remark
            });
>>>>>>> origin/development
        }
        await context.SaveChangesAsync();
    }
}