using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> User { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            
        // Relationships
        // User -> Employee
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Insurer)
            .WithMany(i => i.Patients)
            .HasForeignKey(pi => pi.InsurerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}