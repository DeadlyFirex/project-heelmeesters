using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class DeclarationsConfiguration : IEntityTypeConfiguration<Declaration>
{
    public void Configure(EntityTypeBuilder<Declaration> builder)
    {
        // Relationships
        // Declarations -> Patients
        builder
            .HasOne(d => d.Patient)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declarations -> Employees
        builder
            .HasOne(d => d.Specialist)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.SpecialistId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declaration -> Insurer
        builder
            .HasOne(d => d.Insurer)
            .WithMany(u => u.Declarations)
            .HasForeignKey(du => du.InsurerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Declaration -> Appointment
        builder
            .HasOne(d => d.Appointment)
            .WithMany(a => a.Declarations)
            .HasForeignKey(da => da.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}