using Microsoft.EntityFrameworkCore;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Contexts;

public class ReferralsDbContext : DbContext
{
    public ReferralsDbContext(DbContextOptions<ReferralsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Referral> Referral { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relationships
        // Referrals -> Patients
        modelBuilder.Entity<Referral>()
            .HasOne(r => r.Patient)
            .WithMany(p => p.Referrals)
            .HasForeignKey(rp => rp.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Referrals -> Employees
        modelBuilder.Entity<Referral>()
            .HasOne(u => u.GeneralPractitioner)
            .WithMany(r => r.Referrals)
            .HasForeignKey(ur => ur.GeneralPractitionerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Referrals -> Treatments
        modelBuilder.Entity<Referral>()
            .HasOne(r => r.Treatment)
            .WithMany(t => t.Referrals)
            .HasForeignKey(rt => rt.TreatmentId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // 2. Relatie met Specialism 
        modelBuilder.Entity<Referral>()
            .HasOne(r => r.Specialism)
            .WithMany() 
            .HasForeignKey(rs => rs.SpecialismId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}