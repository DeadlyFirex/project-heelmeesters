using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;
using project_heelmeesters.Server.Models.Interface;

namespace project_heelmeesters.Server.Services;

public class EmployeeImportService : IEmployeeImportService
{
    private readonly SchemaDbContext _context;

    public EmployeeImportService(SchemaDbContext context)
    {
        _context = context;
    }

    public async Task ImportAsync(IEnumerable<EmployeeSeedDto> employees)
    {
        // Fetch all users in one go
        var emails = employees.Select(e => e.UserEmail).Distinct().ToList();
        var users = await _context.User
            .Where(u => emails.Contains(u.Email))
            .ToDictionaryAsync(u => u.Email);

        // Fetch all specialisms in one go
        var allSpecIds = employees.SelectMany(e => e.Specializations).Distinct().ToList();
        var specializations = await _context.EmployeeSpecialism
            .Where(s => allSpecIds.Contains(s.Id))
            .ToListAsync();

        foreach (var dto in employees)
        {
            // Skip if employee already exists
            if (await _context.Employee.AnyAsync(e => e.BigNumber == dto.BigNumber))
                continue;

            // Skip if the linked user does not exist
            if (!users.TryGetValue(dto.UserEmail, out var user))
                continue;

            var employee = new Employee
            {
                BigNumber = dto.BigNumber,
                UserId = user.Id,
                Active = dto.Active,
                Specializations = specializations
                    .Where(s => dto.Specializations.Contains(s.Id))
                    .ToList()
            };

            _context.Employee.Add(employee);
        }

        await _context.SaveChangesAsync();
    }
}
