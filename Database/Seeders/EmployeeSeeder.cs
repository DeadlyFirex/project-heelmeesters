using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Database.Seeders;

public class EmployeeSeeder : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Employee", "employee.json" },
        { "EmployeeRole", "employeeRole.json" },
        { "EmployeeSpecialism", "employeeSpecialism.json" }
    };

    public EmployeeSeeder(IServiceProvider serviceProvider, IHostEnvironment env)
    {
        _serviceProvider = serviceProvider;
        _env = env;
        _basePath = Path.Combine(_env.ContentRootPath, "Database/Data");
    }

    public async Task SeedAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EmployeesDbContext>();
        
        await context.Database.MigrateAsync();
        
        await SeedEmployeesSpecialismsAsync(context);
        await SeedEmployeesRolesAsync(context);
        await SeedEmployeesAsync(context);
    }

    private async Task SeedEmployeesRolesAsync(EmployeesDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["EmployeeRole"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<EmployeeRole>>(json) ?? new List<EmployeeRole>();

        foreach (var item in items)
        {
            var exists = await context.EmployeeRole.AnyAsync(r => r.Name == item.Name);
            if (exists)
                continue;
            
            context.EmployeeRole.Add(new EmployeeRole
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Code = item.Code,
            });
        }
        await context.SaveChangesAsync();
    }

    private async Task SeedEmployeesSpecialismsAsync(EmployeesDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["EmployeeSpecialism"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<EmployeeSpecialism>>(json) ?? new List<EmployeeSpecialism>();

        foreach (var item in items)
        {
            var exists = await context.EmployeeSpecialism.AnyAsync(s => s.Code == item.Code);
            if (exists)
                continue;
            
            context.EmployeeSpecialism.Add(new EmployeeSpecialism
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Code = item.Code
            });
        }
        await context.SaveChangesAsync();
    }
    
    private async Task SeedEmployeesAsync(EmployeesDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Employee"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<EmployeeDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<EmployeeDto>();

        foreach (var dto in items)
        {
            var exists = await context.Employee.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                continue;

            var employee = new Employee
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Gender = dto.Gender,
                PasswordHash = dto.PasswordHash,
                BigNumber = dto.BigNumber
            };

            // Attach roles by code
            if (dto.Roles.Count > 0)
            {
                var roleEntities = await context.EmployeeRole
                    .Where(r => dto.Roles.Contains(r.Code))
                    .ToListAsync();

                foreach (var role in roleEntities)
                {
                    employee.Roles.Add(role);
                }
            }

            // Attach specialisms by code
            if (dto.Specializations.Count > 0)
            {
                var specEntities = await context.EmployeeSpecialism
                    .Where(s => dto.Specializations.Contains(s.Code))
                    .ToListAsync();

                foreach (var spec in specEntities)
                {
                    employee.Specializations.Add(spec);
                }
            }
            context.Employee.Add(employee);
        }
        await context.SaveChangesAsync();
    }
}