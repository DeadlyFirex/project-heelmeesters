using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class PatientsContext : DbContext
{
    public PatientsContext(DbContextOptions<PatientsContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patient { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}