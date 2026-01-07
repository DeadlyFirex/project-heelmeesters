using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using project_heelmeesters.Server.Database.Models;

namespace project_heelmeesters.Server.Database.Configurations;

public class DeclarationLinesConfiguration : IEntityTypeConfiguration<DeclarationLine>
{
    public void Configure(EntityTypeBuilder<DeclarationLine> builder)
    {
        // Relationships
        // DeclarationLine -> Treatment
        builder
            .HasOne(d => d.Treatment)
            .WithMany(t => t.Lines)
            .HasForeignKey(dt => dt.TreatmentId)
            .OnDelete(DeleteBehavior.NoAction);
        
        // DeclarationLine -> Declaration
        builder
            .HasOne(d => d.Declaration)
            .WithMany(l => l.Lines)
            .HasForeignKey(dl => dl.DeclarationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}