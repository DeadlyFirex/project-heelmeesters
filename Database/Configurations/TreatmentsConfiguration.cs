using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class TreatmentsConfiguration : IEntityTypeConfiguration<Treatment>
{
    public void Configure(EntityTypeBuilder<Treatment> builder)
    {
        // Relationships
        // Treatments -> Specialisms
        builder
            .HasOne(s => s.Specialism)
            .WithMany(t => t.Treatments)
            .HasForeignKey(st => st.SpecialismId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}