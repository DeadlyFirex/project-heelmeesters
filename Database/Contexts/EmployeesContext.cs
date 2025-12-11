using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class EmployeesContext : DbContext
{
    public EmployeesContext(DbContextOptions<EmployeesContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employee { get; set; } = null!;
    public DbSet<EmployeeRole> EmployeeRole { get; set; } = null!;
    public DbSet<EmployeeSpecialism> EmployeeSpecialism { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}
