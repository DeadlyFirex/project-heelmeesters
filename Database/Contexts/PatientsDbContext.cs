using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class PatientsDbContext : DbContext
{
    public PatientsDbContext(DbContextOptions<PatientsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patient { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            
        // Relationships
        // Patient -> User
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.User)
            .WithOne(e => e.Patient)
            .HasForeignKey<Patient>(pe => pe.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Patient -> Employee
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.GeneralPractitioner)
            .WithMany(e => e.Patients)
            .HasForeignKey(pe => pe.GeneralPractitionerId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Relationships
        // User -> Insurer
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Insurer)
            .WithMany(i => i.Patients)
            .HasForeignKey(pi => pi.InsurerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}