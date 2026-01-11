using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Contexts;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.DTO;

public interface IEmployeeImportService
{
    Task ImportAsync(IEnumerable<EmployeeSeedDto> employees);
}

public class EmployeeImportService : IEmployeeImportService
{
    private readonly SchemaDbContext _context;

    public EmployeeImportService(SchemaDbContext context)
    {
        _context = context;
    }

    public async Task ImportAsync(IEnumerable<EmployeeSeedDto> employees)
    {
        foreach (var dto in employees)
        {
            // Controleer of employee al bestaat op BigNumber
            if (await _context.Employee.AnyAsync(e => e.BigNumber == dto.BigNumber))
                continue;

            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == dto.UserEmail);
            if (user == null)
                throw new Exception($"User with email {dto.UserEmail} not found");

            var employee = new Employee
            {
                BigNumber = dto.BigNumber,
                UserId = user.Id,
                Active = dto.Active
            };

            if (dto.Specializations.Count > 0)
            {
                var specs = await _context.EmployeeSpecialism
                    .Where(s => dto.Specializations.Contains(s.Id))
                    .ToListAsync();

                foreach (var spec in specs)
                    employee.Specializations.Add(spec);
            }

            _context.Employee.Add(employee);
        }

        await _context.SaveChangesAsync();
    }
}
