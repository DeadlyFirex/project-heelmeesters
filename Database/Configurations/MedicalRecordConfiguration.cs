using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        // Relationships
        // MedicalRecord -> Patient
        builder
            .HasOne(mr => mr.Patient)
            .WithOne(p => p.MedicalRecord)
            .HasForeignKey<MedicalRecord>(mr => mr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // MedicalRecord -> Employee
        builder
            .HasOne(a => a.Specialist)
            .WithMany(e => e.MedicalRecords)
            .HasForeignKey(ae => ae.SpecialistId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}


