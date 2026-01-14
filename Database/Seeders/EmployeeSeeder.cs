using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Enums;
using project_heelmeesters.Server.Models.Interface;
using System.Text.Json;

namespace project_heelmeesters.Server.Database.Seeders;

public class EmployeeSeeder : IDataSeeder
{
    public SeederOrderEnum Order => SeederOrderEnum.Employee;

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _env;
    private readonly string _basePath;
    private readonly IDictionary<string, string> _basePaths = new Dictionary<string, string>()
    {
        { "Employee", "employee.json" },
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
        var context = scope.ServiceProvider.GetRequiredService<SchemaDbContext>();
        
        await context.Database.MigrateAsync();
        
        await SeedEmployeesSpecialismsAsync(context);
        await SeedEmployeesAsync(context);
    }

    private async Task SeedEmployeesSpecialismsAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["EmployeeSpecialism"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);
        var items = JsonSerializer.Deserialize<List<EmployeeSpecialism>>(json) ?? new List<EmployeeSpecialism>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.EmployeeSpecialism ON");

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

        if (_env.IsProduction()) await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.EmployeeSpecialism OFF");
        await transaction.CommitAsync();
    }
    
    private async Task SeedEmployeesAsync(SchemaDbContext context)
    {
        var path = Path.Combine(_basePath, _basePaths["Employee"]);
        if (!File.Exists(path)) return;

        var json = await File.ReadAllTextAsync(path);

        var items = JsonSerializer.Deserialize<List<EmployeeDto>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<EmployeeDto>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Employee ON");
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Employee NOCHECK CONSTRAINT ALL");
        }


        foreach (var dto in items)
        {
            var exists = await context.Employee.AnyAsync(u => u.BigNumber == dto.BigNumber);
            if (exists)
                continue;

            var employee = new Employee
            {
                Id = dto.Id,
                BigNumber = dto.BigNumber,
                UserId = dto.UserId,
                Active = dto.Active,
            };

            // Attach specialisms by code
            if (dto.Specializations.Count > 0)
            {
                var specEntities = await context.EmployeeSpecialism
                    .Where(s => dto.Specializations.Contains(s.Id))
                    .ToListAsync();

                foreach (var spec in specEntities)
                {
                    employee.Specializations.Add(spec);
                }
            }
            context.Employee.Add(employee);
        }
        await context.SaveChangesAsync();

        if (_env.IsProduction())
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE Employee WITH CHECK CHECK CONSTRAINT ALL");
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Employee OFF");
        }
        await transaction.CommitAsync();
    }
}