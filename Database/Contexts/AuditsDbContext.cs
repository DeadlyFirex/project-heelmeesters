using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class AuditsDbContext : DbContext
{
    public AuditsDbContext(DbContextOptions<AuditsDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Audit> Audit { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
