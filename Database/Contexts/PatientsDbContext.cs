using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;
using project_heelmeesters.Server.Models.Abstract;

namespace project_heelmeesters.Server.Database.Contexts;

public class PatientsDbContext : DbContext
{
    public PatientsDbContext(DbContextOptions<PatientsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patient { get; set; } = null!;
    
    public DbSet<Referral> Referrals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            
        // Relationships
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