using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class TreatmentsContext : DbContext
{
    public TreatmentsContext(DbContextOptions<TreatmentsContext> options)
        : base(options)
    {
    }
    
    public DbSet<Treatment> Treatment { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}