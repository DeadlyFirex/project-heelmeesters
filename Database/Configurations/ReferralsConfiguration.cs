using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class ReferralsConfiguration : IEntityTypeConfiguration<Referral>
{
    public void Configure(EntityTypeBuilder<Referral> builder)
    {
        // Relationships
        // Referrals -> Patients
        builder
            .HasOne(r => r.Patient)
            .WithMany(p => p.Referrals)
            .HasForeignKey(rp => rp.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Referrals -> Employees
        builder
            .HasOne(u => u.GeneralPractitioner)
            .WithMany(r => r.Referrals)
            .HasForeignKey(ur => ur.GeneralPractitionerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Referrals -> Treatments
        builder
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