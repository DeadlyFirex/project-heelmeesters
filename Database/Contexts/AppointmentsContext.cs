using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class AppointmentsContext : DbContext
{
    public AppointmentsContext(DbContextOptions<AppointmentsContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}

