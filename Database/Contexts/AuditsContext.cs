using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class AuditsContext : DbContext
{
    public AuditsContext(DbContextOptions<AuditsContext> options)
        : base(options)
    {
    }
    
    public DbSet<Audit> Audit { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchemaDbContext).Assembly);
    }
}
