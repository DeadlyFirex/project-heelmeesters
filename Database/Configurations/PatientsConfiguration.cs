using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class PatientsConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        // Relationships
        // Patient -> User
        builder
            .HasOne(p => p.User)
            .WithOne(e => e.Patient)
            .HasForeignKey<Patient>(pe => pe.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Patient -> Employee
        builder
            .HasOne(p => p.GeneralPractitioner)
            .WithMany(e => e.Patients)
            .HasForeignKey(pe => pe.GeneralPractitionerId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Relationships
        // Patient -> Insurer
        builder
            .HasOne(p => p.Insurer)
            .WithMany(i => i.Patients)
            .HasForeignKey(pi => pi.InsurerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}