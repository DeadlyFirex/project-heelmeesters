using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class AppointmentsConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        // Relationships
        // Appointments -> Patient
        builder
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(ap => ap.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Employee
        builder
            .HasOne(a => a.Specialist)
            .WithMany(e => e.Appointments)
            .HasForeignKey(ae => ae.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Referral
        builder
            .HasOne(a => a.Referral)
            .WithOne(r => r.Appointment)
            .HasForeignKey<Appointment>(ar => ar.ReferralId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}