using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Abstract;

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
        modelBuilder.Entity<IUser>()
            .HasDiscriminator<string>("UserType")
            .HasValue<Employee>("Employee")
            .HasValue<Patient>("Patient");
        
        // Relationships
        // AuditTrail -> User
        modelBuilder.Entity<Audit>()
            .HasOne(a => a.User)
            .WithMany(u => u.Audits)
            .HasForeignKey(au => au.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
